#if GS2_ENABLE_PURCHASING && GS2_IAP_5_0_0_OR_NEWER

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Gs2.Core.Exception;
using Gs2.Core.Model;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Gs2.Unity.Util
{
    public enum IAPPurchaseOwner
    {
        Unknown,
        ThisAccount,
        AnotherAccount,
    }

    public class IAPStorePurchase
    {
        internal IAPStorePurchase(PendingOrder order, string productId, string receipt, IAPPurchaseOwner owner)
        {
            Order = order;
            ProductId = productId;
            Receipt = receipt;
            Owner = owner;
        }

        public PendingOrder Order { get; }
        public string ProductId { get; }
        public string TransactionId => Order.Info.TransactionID;
        public string Receipt { get; }
        public IAPPurchaseOwner Owner { get; }
    }

    public class IAPStore : IDisposable
    {
        public static IAPStore Current { get; private set; }

        public static string DefaultStoreName =>
            Application.platform == RuntimePlatform.Android && UnityIAPServices.GetDefaultStore() == nameof(AppStore.fake)
                ? GooglePlay.Name
                : null;

        public static string GoogleAccountId(string userId)
        {
            using (var sha = SHA256.Create()) {
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(userId)));
            }
        }

        public StoreController Controller { get; }
        public string UserId { get; set; }
        public TimeSpan ConfirmTimeout { get; set; } = TimeSpan.FromSeconds(30);
        public TimeSpan PurchaseTimeout { get; set; } = TimeSpan.FromMinutes(3);
        public IReadOnlyList<IAPStorePurchase> Pending => _pending.ToArray();
        public event Action<IAPStorePurchase> OnPending;

        private readonly List<IAPStorePurchase> _pending = new List<IAPStorePurchase>();
        private readonly HashSet<string> _confirmed = new HashSet<string>();
        private readonly HashSet<string> _confirmRequested = new HashSet<string>();
        private readonly Dictionary<string, Task> _confirming = new Dictionary<string, Task>();
        private readonly Dictionary<string, TaskCompletionSource<bool>> _confirmations = new Dictionary<string, TaskCompletionSource<bool>>();
        private TaskCompletionSource<bool> _productsFetched;
        private TaskCompletionSource<bool> _purchasesFetched;
        private string _purchasingProductId;
        private TaskCompletionSource<IAPStorePurchase> _purchase;
        private bool _starting;
        private bool _started;
        private bool _disposed;

        public IAPStore(string storeName = null)
        {
            Controller = UnityIAPServices.StoreController(storeName ?? DefaultStoreName);
            Controller.OnProductsFetched += OnProductsFetched;
            Controller.OnProductsFetchFailed += OnProductsFetchFailed;
            Controller.OnPurchasesFetched += OnPurchasesFetched;
            Controller.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
            Controller.OnPurchasePending += OnPurchasePending;
            Controller.OnPurchaseDeferred += OnPurchaseDeferred;
            Controller.OnPurchaseFailed += OnPurchaseFailed;
            Controller.OnPurchaseConfirmed += OnPurchaseConfirmed;
            Controller.OnStoreDisconnected += OnStoreDisconnected;
        }

        public async Task StartAsync(IEnumerable<ProductDefinition> products)
        {
            if (_disposed) {
                throw new ObjectDisposedException(nameof(IAPStore));
            }
            if (Current != null && Current != this) {
                throw new InvalidOperationException("Another IAPStore is running. Dispose it before starting a new one.");
            }
            if (_starting || _started) {
                throw new InvalidOperationException("This IAPStore is already started.");
            }
            _starting = true;
            try {
                try {
                    await Controller.Connect();
                }
                catch (Exception e) {
                    throw new BadGatewayException("failed to connect to the store: " + e.Message);
                }
                _productsFetched = NewSource<bool>();
                Controller.FetchProducts(products.ToList());
                await _productsFetched.Task;
                _purchasesFetched = NewSource<bool>();
                Controller.FetchPurchases();
                await _purchasesFetched.Task;
                if (_disposed) {
                    throw new ObjectDisposedException(nameof(IAPStore));
                }
                _started = true;
                Current = this;
            }
            finally {
                _starting = false;
            }
        }

        public async Task<IAPStorePurchase> PurchaseAsync(string productId)
        {
            if (!_started || _disposed) {
                throw new InvalidOperationException("Call StartAsync before buying.");
            }
            var product = Controller.GetProductById(productId);
            var definitionId = product?.definition?.id ?? productId;
            var pending = _pending.FirstOrDefault(purchase => purchase.ProductId == definitionId);
            if (pending != null) {
                if (!_confirmRequested.Contains(pending.TransactionId)) {
                    return pending;
                }
                await ConfirmTransaction(pending.Order, pending.TransactionId);
            }
            if (_purchase != null) {
                throw new ConflictException(new[] {
                    new RequestError("state", "money.state.state.error.running")
                });
            }
            if (product == null || !product.availableToPurchase) {
                throw new BadGatewayException("product not available: " + productId);
            }
            BindAccount();
            _purchasingProductId = definitionId;
            _purchase = NewSource<IAPStorePurchase>();
            var waiting = _purchase.Task;
            try {
                Controller.PurchaseProduct(product);
                if (await Task.WhenAny(waiting, Task.Delay(PurchaseTimeout)) != waiting) {
                    throw new BadGatewayException("the store did not answer the purchase in time: " + productId);
                }
                return await waiting;
            }
            finally {
                _purchase = null;
                _purchasingProductId = null;
            }
        }

        public async Task CompleteAsync(IAPStorePurchase purchase, Func<string, string, Task> grant)
        {
            try {
                await grant(purchase.Receipt, purchase.TransactionId);
            }
            catch (Exception e) when (ReceiptErrors.IsAlreadyGranted(e)) {
            }
            await ConfirmAsync(purchase);
        }

        public Task ConfirmAsync(IAPStorePurchase purchase)
        {
            return ConfirmTransaction(purchase.Order, purchase.TransactionId);
        }

        internal void ConfirmInBackground(PendingOrder order)
        {
            ConfirmTransaction(order, order.Info.TransactionID).ContinueWith(
                failed => Debug.LogWarning("failed to confirm the store purchase: " + failed.Exception?.GetBaseException().Message),
                TaskContinuationOptions.OnlyOnFaulted
            );
        }

        internal async Task<PurchaseParameters> PurchaseForUtilAsync(string productId)
        {
            var purchase = await PurchaseAsync(productId);
            if (purchase.Owner == IAPPurchaseOwner.AnotherAccount) {
                throw new BadGatewayException("the pending purchase of " + productId + " was made by another account");
            }
            return new PurchaseParameters {
                receipt = purchase.Receipt,
                transactionId = purchase.TransactionId,
                controller = Controller,
                order = purchase.Order,
            };
        }

        private Task ConfirmTransaction(PendingOrder order, string transactionId)
        {
            if (_confirmed.Contains(transactionId)) {
                _pending.RemoveAll(item => item.TransactionId == transactionId);
                return Task.CompletedTask;
            }
            if (_confirming.TryGetValue(transactionId, out var confirming)) {
                return confirming;
            }
            _confirmRequested.Add(transactionId);
            var task = Confirm(order, transactionId);
            if (!task.IsCompleted) {
                _confirming[transactionId] = task;
            }
            return task;
        }

        private async Task Confirm(PendingOrder order, string transactionId)
        {
            var confirmation = NewSource<bool>();
            _confirmations[transactionId] = confirmation;
            try {
                Controller.ConfirmPurchase(order);
                var timeout = Task.Delay(ConfirmTimeout);
                if (await Task.WhenAny(confirmation.Task, timeout) != confirmation.Task) {
                    throw new BadGatewayException("the store did not confirm the purchase in time: " + transactionId);
                }
                await confirmation.Task;
            }
            finally {
                _confirming.Remove(transactionId);
                if (_confirmations.TryGetValue(transactionId, out var current) && current == confirmation) {
                    _confirmations.Remove(transactionId);
                }
            }
        }

        private void BindAccount()
        {
            Controller.AppleStoreExtendedService?.SetAppAccountToken(
                Guid.TryParse(UserId, out var token) ? token : Guid.Empty
            );
            if (!string.IsNullOrEmpty(UserId)) {
                Controller.GooglePlayStoreExtendedService?.SetObfuscatedAccountId(GoogleAccountId(UserId));
            }
        }

        private IAPPurchaseOwner OwnerOf(IOrderInfo info)
        {
            if (string.IsNullOrEmpty(UserId)) {
                return IAPPurchaseOwner.Unknown;
            }
            var appAccountToken = info.Apple?.AppAccountToken;
            if (appAccountToken.HasValue && appAccountToken.Value != Guid.Empty) {
                return Guid.TryParse(UserId, out var token) && token == appAccountToken.Value
                    ? IAPPurchaseOwner.ThisAccount
                    : IAPPurchaseOwner.AnotherAccount;
            }
            var obfuscatedAccountId = info.Google?.ObfuscatedAccountId;
            if (!string.IsNullOrEmpty(obfuscatedAccountId)) {
                return obfuscatedAccountId == GoogleAccountId(UserId)
                    ? IAPPurchaseOwner.ThisAccount
                    : IAPPurchaseOwner.AnotherAccount;
            }
            return IAPPurchaseOwner.Unknown;
        }

        private static string ProductIdOf(Order order)
        {
            var fromCart = order?.CartOrdered?.Items()?.FirstOrDefault()?.Product?.definition?.id;
            if (!string.IsNullOrEmpty(fromCart)) {
                return fromCart;
            }
            return order?.Info?.PurchasedProductInfo?.FirstOrDefault()?.productId;
        }

        private void OnProductsFetched(List<Product> products)
        {
            _productsFetched?.TrySetResult(true);
        }

        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Debug.LogWarning("failed to fetch the store's products: " + failure.FailureReason);
            _productsFetched?.TrySetResult(false);
        }

        private void OnPurchasesFetched(Orders orders)
        {
            foreach (var order in orders.PendingOrders) {
                OnPurchasePending(order);
            }
            _purchasesFetched?.TrySetResult(true);
        }

        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
        {
            _purchasesFetched?.TrySetException(new BadGatewayException(
                "failed to fetch purchases: " + failure.FailureReason + " " + failure.Message
            ));
        }

        private void OnPurchasePending(PendingOrder order)
        {
            var transactionId = order?.Info?.TransactionID;
            if (string.IsNullOrEmpty(transactionId) ||
                _confirmed.Contains(transactionId) ||
                _pending.Any(item => item.TransactionId == transactionId)) {
                return;
            }
            var productId = ProductIdOf(order);
            string receipt;
            try {
                receipt = IAPUtil.BuildReceipt(order.Info);
            }
            catch (Gs2Exception e) {
                if (_purchase == null || productId != _purchasingProductId || !_purchase.TrySetException(e)) {
                    Debug.LogWarning("skipped a pending store purchase without a usable receipt: " + e.Message);
                }
                return;
            }
            var purchase = new IAPStorePurchase(order, productId, receipt, OwnerOf(order.Info));
            _pending.Add(purchase);
            if (_purchase != null && productId == _purchasingProductId && _purchase.TrySetResult(purchase)) {
                return;
            }
            if (_started) {
                OnPending?.Invoke(purchase);
            }
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            if (_purchase == null) {
                return;
            }
            var productId = ProductIdOf(order);
            if (productId != null && productId != _purchasingProductId) {
                return;
            }
            _purchase.TrySetException(new BadGatewayException("purchase deferred: " + _purchasingProductId));
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            if (_purchase == null) {
                return;
            }
            var productId = ProductIdOf(order);
            if (productId != null && productId != _purchasingProductId) {
                return;
            }
            _purchase.TrySetException(order.FailureReason == PurchaseFailureReason.UserCancelled
                ? (Exception)new UserCancelException("purchase cancelled: " + _purchasingProductId)
                : new BadGatewayException(order.FailureReason + " " + order.Details));
        }

        private void OnStoreDisconnected(StoreConnectionFailureDescription failure)
        {
            _purchase?.TrySetException(new BadGatewayException("the store disconnected: " + failure?.message));
        }

        private void OnPurchaseConfirmed(Order order)
        {
            var transactionId = order?.Info?.TransactionID;
            if (string.IsNullOrEmpty(transactionId)) {
                return;
            }
            _confirmations.TryGetValue(transactionId, out var confirmation);
            if (order is FailedOrder failed) {
                if (failed.FailureReason == PurchaseFailureReason.ExistingPurchasePending) {
                    return;
                }
                if (failed.FailureReason != PurchaseFailureReason.DuplicateTransaction) {
                    confirmation?.TrySetException(new BadGatewayException(failed.FailureReason + " " + failed.Details));
                    return;
                }
            }
            _confirmed.Add(transactionId);
            _confirmRequested.Remove(transactionId);
            _pending.RemoveAll(item => item.TransactionId == transactionId);
            confirmation?.TrySetResult(true);
        }

        private static TaskCompletionSource<T> NewSource<T>()
        {
            return new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void Dispose()
        {
            if (_disposed) {
                return;
            }
            _disposed = true;
            Controller.OnProductsFetched -= OnProductsFetched;
            Controller.OnProductsFetchFailed -= OnProductsFetchFailed;
            Controller.OnPurchasesFetched -= OnPurchasesFetched;
            Controller.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
            Controller.OnPurchasePending -= OnPurchasePending;
            Controller.OnPurchaseDeferred -= OnPurchaseDeferred;
            Controller.OnPurchaseFailed -= OnPurchaseFailed;
            Controller.OnPurchaseConfirmed -= OnPurchaseConfirmed;
            Controller.OnStoreDisconnected -= OnStoreDisconnected;
            _purchase?.TrySetCanceled();
            _productsFetched?.TrySetCanceled();
            _purchasesFetched?.TrySetCanceled();
            foreach (var confirmation in _confirmations.Values.ToList()) {
                confirmation.TrySetCanceled();
            }
            if (Current == this) {
                Current = null;
            }
        }
    }
}

#endif
