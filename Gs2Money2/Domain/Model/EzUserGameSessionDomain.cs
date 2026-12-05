/*
 * Copyright 2016 Game Server Services, Inc. or its affiliates. All Rights
 * Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */
// ReSharper disable RedundantNameQualifier
// ReSharper disable RedundantUsingDirective
// ReSharper disable CheckNamespace
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable UseObjectOrCollectionInitializer
// ReSharper disable ArrangeThisQualifier
// ReSharper disable NotAccessedField.Local

#pragma warning disable 1998

using System;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Gs2Money2.Domain.Iterator;
using Gs2.Gs2Money2.Request;
using Gs2.Gs2Money2.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
using Gs2.Core.Util;
#if UNITY_2017_1_OR_NEWER
using UnityEngine.Scripting;
using System.Collections;
    #if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
using System.Collections.Generic;
    #endif
#else
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Unity.Gs2Money2.Domain.Model
{

    public partial class EzUserGameSessionDomain {
        private readonly Gs2.Gs2Money2.Domain.Model.UserAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public Gs2.Unity.Gs2Money2.Model.EzDepositTransaction[] WithdrawTransactions => _domain.WithdrawTransactions.Select(Gs2.Unity.Gs2Money2.Model.EzDepositTransaction.FromModel).ToArray();
        public string? NextPageToken => _domain.NextPageToken;
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;

        public EzUserGameSessionDomain(
            Gs2.Gs2Money2.Domain.Model.UserAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to AllocateSubscriptionStatusFuture.")]
        public IFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> AllocateSubscriptionStatus(
            string receipt,
            string duplicationAvoider = null
        )
        {
            return AllocateSubscriptionStatusFuture(
                receipt,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> AllocateSubscriptionStatusFuture(
            string receipt,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.AllocateSubscriptionStatusFuture(
                        new AllocateSubscriptionStatusRequest()
                            .WithReceipt(receipt)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> AllocateSubscriptionStatusAsync(
            #else
        public async Task<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> AllocateSubscriptionStatusAsync(
            #endif
            string receipt,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.AllocateSubscriptionStatusAsync(
                    new AllocateSubscriptionStatusRequest()
                        .WithReceipt(receipt)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to TakeOverSubscriptionStatusFuture.")]
        public IFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> TakeOverSubscriptionStatus(
            string receipt,
            string duplicationAvoider = null
        )
        {
            return TakeOverSubscriptionStatusFuture(
                receipt,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> TakeOverSubscriptionStatusFuture(
            string receipt,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.TakeoverSubscriptionStatusFuture(
                        new TakeoverSubscriptionStatusRequest()
                            .WithReceipt(receipt)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> TakeOverSubscriptionStatusAsync(
            #else
        public async Task<Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain> TakeOverSubscriptionStatusAsync(
            #endif
            string receipt,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.TakeoverSubscriptionStatusAsync(
                    new TakeoverSubscriptionStatusRequest()
                        .WithReceipt(receipt)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2Money2.Model.EzWallet> Wallets(
        )
        {
            return new Gs2.Unity.Gs2Money2.Domain.Iterator.EzListIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2Money2.Model.EzWallet> WalletsAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2Money2.Model.EzWallet>(async (writer, token) =>
            {
                var it = _domain.WalletsAsync(
                ).GetAsyncEnumerator();
                try
                {
                    while(
                        await this._connection.RunIteratorAsync(
                            this._gameSession,
                            async () =>
                            {
                                return await it.MoveNextAsync();
                            },
                            () => {
                                it = _domain.WalletsAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2Money2.Model.EzWallet.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2Money2.Model.EzWallet> WalletsAsync(
        )
        {
            var it = _domain.WalletsAsync(
            ).GetAsyncEnumerator();
            try
            {
                while(
                    await this._connection.RunIteratorAsync(
                        this._gameSession,
                        async () =>
                        {
                            return await it.MoveNextAsync();
                        },
                        () => {
                            it = _domain.WalletsAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2Money2.Model.EzWallet.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeWallets(
            Action<Gs2.Unity.Gs2Money2.Model.EzWallet[]> callback
        ) {
            return this._domain.SubscribeWallets(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2Money2.Model.EzWallet.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeWallets(
            ulong callbackId
        ) {
            this._domain.UnsubscribeWallets(
                callbackId
            );
        }

        public void InvalidateWallets(
        ) {
            this._domain.InvalidateWallets(
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus> SubscriptionStatuses(
        )
        {
            return new Gs2.Unity.Gs2Money2.Domain.Iterator.EzListSubscriptionStatusesIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus> SubscriptionStatusesAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus>(async (writer, token) =>
            {
                var it = _domain.SubscriptionStatusesAsync(
                ).GetAsyncEnumerator();
                try
                {
                    while(
                        await this._connection.RunIteratorAsync(
                            this._gameSession,
                            async () =>
                            {
                                return await it.MoveNextAsync();
                            },
                            () => {
                                it = _domain.SubscriptionStatusesAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus> SubscriptionStatusesAsync(
        )
        {
            var it = _domain.SubscriptionStatusesAsync(
            ).GetAsyncEnumerator();
            try
            {
                while(
                    await this._connection.RunIteratorAsync(
                        this._gameSession,
                        async () =>
                        {
                            return await it.MoveNextAsync();
                        },
                        () => {
                            it = _domain.SubscriptionStatusesAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeSubscriptionStatuses(
            Action<Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus[]> callback
        ) {
            return this._domain.SubscribeSubscriptionStatuses(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2Money2.Model.EzSubscriptionStatus.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeSubscriptionStatuses(
            ulong callbackId
        ) {
            this._domain.UnsubscribeSubscriptionStatuses(
                callbackId
            );
        }

        public void InvalidateSubscriptionStatuses(
        ) {
            this._domain.InvalidateSubscriptionStatuses(
            );
        }

        public Gs2.Unity.Gs2Money2.Domain.Model.EzWalletGameSessionDomain Wallet(
            int slot
        ) {
            return new Gs2.Unity.Gs2Money2.Domain.Model.EzWalletGameSessionDomain(
                _domain.Wallet(
                    slot
                ),
                this._gameSession,
                this._connection
            );
        }

        public Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain SubscriptionStatus(
            string contentName
        ) {
            return new Gs2.Unity.Gs2Money2.Domain.Model.EzSubscriptionStatusGameSessionDomain(
                _domain.SubscriptionStatus(
                    contentName
                ),
                this._gameSession,
                this._connection
            );
        }

    }
}
