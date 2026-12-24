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
 *
 * deny overwrite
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
using Gs2.Gs2Account.Domain.Iterator;
using Gs2.Gs2Account.Request;
using Gs2.Gs2Account.Result;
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

namespace Gs2.Unity.Gs2Account.Domain.Model
{

    public partial class EzAccountGameSessionDomain {
        private readonly Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public Gs2.Unity.Gs2Account.Model.EzBanStatus[] BanStatuses => _domain.BanStatuses.Select(Gs2.Unity.Gs2Account.Model.EzBanStatus.FromModel).ToArray();
        public string? Body => _domain.Body;
        public string? Signature => _domain.Signature;
        public string? NextPageToken => _domain.NextPageToken;
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;

        public EzAccountGameSessionDomain(
            Gs2.Gs2Account.Domain.Model.AccountAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to RequestDeletionFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> RequestDeletion(
            string duplicationAvoider = null
        )
        {
            return RequestDeletionFuture(
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> RequestDeletionFuture(
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.RequestDeletionFuture(
                        new RequestDeletionRequest()
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> RequestDeletionAsync(
            #else
        public async Task<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> RequestDeletionAsync(
            #endif
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.RequestDeletionAsync(
                    new RequestDeletionRequest()
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ExecuteDeletionFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> ExecuteDeletion(
            string duplicationAvoider = null
        )
        {
            return ExecuteDeletionFuture(
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> ExecuteDeletionFuture(
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.ExecuteDeletionFuture(
                        new ExecuteDeletionRequest()
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> ExecuteDeletionAsync(
            #else
        public async Task<Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain> ExecuteDeletionAsync(
            #endif
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.ExecuteDeletionAsync(
                    new ExecuteDeletionRequest()
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Account.Domain.Model.EzAccountGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to IssueTakeOverCodeFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> IssueTakeOverCode(
            int type
        )
        {
            return IssueTakeOverCodeFuture(
                type
            );
        }

        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> IssueTakeOverCodeFuture(
            int type
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.IssueTakeOverCodeFuture(
                        new IssueTakeOverCodeRequest()
                            .WithType(type)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> IssueTakeOverCodeAsync(
            #else
        public async Task<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> IssueTakeOverCodeAsync(
            #endif
            int type
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.IssueTakeOverCodeAsync(
                    new IssueTakeOverCodeRequest()
                        .WithType(type)
                )
            );
            return new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to UpdateTakeOverSettingOpenIdConnectFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> UpdateTakeOverSettingOpenIdConnect(
            int type,
            string idToken,
            string? authorizationCode = null,
            string duplicationAvoider = null
        )
        {
            return UpdateTakeOverSettingOpenIdConnectFuture(
                type,
                idToken,
                authorizationCode,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> UpdateTakeOverSettingOpenIdConnectFuture(
            int type,
            string idToken,
            string? authorizationCode = null,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.UpdateTakeOverOpenIdConnectFuture(
                        new UpdateTakeOverOpenIdConnectRequest()
                            .WithType(type)
                            .WithIdToken(idToken)
                            .WithAuthorizationCode(authorizationCode)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> UpdateTakeOverSettingOpenIdConnectAsync(
            #else
        public async Task<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> UpdateTakeOverSettingOpenIdConnectAsync(
            #endif
            int type,
            string idToken,
            string? authorizationCode = null,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.UpdateTakeOverOpenIdConnectAsync(
                    new UpdateTakeOverOpenIdConnectRequest()
                        .WithType(type)
                        .WithIdToken(idToken)
                        .WithAuthorizationCode(authorizationCode)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to DeleteTakeOverSettingFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> DeleteTakeOverSetting(
            int type,
            string duplicationAvoider = null
        )
        {
            return DeleteTakeOverSettingFuture(
                type,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> DeleteTakeOverSettingFuture(
            int type,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.DeleteTakeOverFuture(
                        new DeleteTakeOverRequest()
                            .WithType(type)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> DeleteTakeOverSettingAsync(
            #else
        public async Task<Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain> DeleteTakeOverSettingAsync(
            #endif
            int type,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.DeleteTakeOverAsync(
                    new DeleteTakeOverRequest()
                        .WithType(type)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2Account.Model.EzTakeOver> TakeOvers(
        )
        {
            return new Gs2.Unity.Gs2Account.Domain.Iterator.EzListTakeOverSettingsIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2Account.Model.EzTakeOver> TakeOversAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2Account.Model.EzTakeOver>(async (writer, token) =>
            {
                var it = _domain.TakeOversAsync(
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
                                it = _domain.TakeOversAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2Account.Model.EzTakeOver.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2Account.Model.EzTakeOver> TakeOversAsync(
        )
        {
            var it = _domain.TakeOversAsync(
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
                            it = _domain.TakeOversAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2Account.Model.EzTakeOver.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeTakeOvers(
            Action<Gs2.Unity.Gs2Account.Model.EzTakeOver[]> callback
        ) {
            return this._domain.SubscribeTakeOvers(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2Account.Model.EzTakeOver.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeTakeOvers(
            ulong callbackId
        ) {
            this._domain.UnsubscribeTakeOvers(
                callbackId
            );
        }

        public void InvalidateTakeOvers(
        ) {
            this._domain.InvalidateTakeOvers(
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2Account.Model.EzPlatformId> PlatformIds(
        )
        {
            return new Gs2.Unity.Gs2Account.Domain.Iterator.EzListPlatformIdSettingsIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2Account.Model.EzPlatformId> PlatformIdsAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2Account.Model.EzPlatformId>(async (writer, token) =>
            {
                var it = _domain.PlatformIdsAsync(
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
                                it = _domain.PlatformIdsAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2Account.Model.EzPlatformId.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2Account.Model.EzPlatformId> PlatformIdsAsync(
        )
        {
            var it = _domain.PlatformIdsAsync(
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
                            it = _domain.PlatformIdsAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2Account.Model.EzPlatformId.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribePlatformIds(
            Action<Gs2.Unity.Gs2Account.Model.EzPlatformId[]> callback
        ) {
            return this._domain.SubscribePlatformIds(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2Account.Model.EzPlatformId.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribePlatformIds(
            ulong callbackId
        ) {
            this._domain.UnsubscribePlatformIds(
                callbackId
            );
        }

        public void InvalidatePlatformIds(
        ) {
            this._domain.InvalidatePlatformIds(
            );
        }

        public Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain TakeOver(
            int type
        ) {
            return new Gs2.Unity.Gs2Account.Domain.Model.EzTakeOverGameSessionDomain(
                _domain.TakeOver(
                    type
                ),
                this._gameSession,
                this._connection
            );
        }

        public Gs2.Unity.Gs2Account.Domain.Model.EzPlatformIdGameSessionDomain PlatformId(
            int type
        ) {
            return new Gs2.Unity.Gs2Account.Domain.Model.EzPlatformIdGameSessionDomain(
                _domain.PlatformId(
                    type
                ),
                this._gameSession,
                this._connection
            );
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Unity.Gs2Account.Model.EzAccount> Model()
        {
            return ModelFuture();
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Account.Model.EzAccount> ModelAsync()
            #else
        public async Task<Gs2.Unity.Gs2Account.Model.EzAccount> ModelAsync()
            #endif
        {
            var item = await this._connection.RunAsync(
                this._gameSession,
                async () =>
                {
                    return await _domain.ModelAsync();
                }
            );
            if (item == null) {
                return null;
            }
            return Gs2.Unity.Gs2Account.Model.EzAccount.FromModel(
                item
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Unity.Gs2Account.Model.EzAccount> ModelFuture()
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Account.Model.EzAccount> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => {
                    	return _domain.ModelFuture();
                    }
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                var item = future.Result;
                if (item == null) {
                    self.OnComplete(null);
                    yield break;
                }
                self.OnComplete(Gs2.Unity.Gs2Account.Model.EzAccount.FromModel(
                    item
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Account.Model.EzAccount>(Impl);
        }
        #endif

        public void Invalidate()
        {
            this._domain.Invalidate();
        }

        public ulong Subscribe(Action<Gs2.Unity.Gs2Account.Model.EzAccount> callback)
        {
            return this._domain.Subscribe(item => {
                callback.Invoke(item == null ? null : Gs2.Unity.Gs2Account.Model.EzAccount.FromModel(
                    item
                ));
            });
        }

        public void Unsubscribe(ulong callbackId)
        {
            this._domain.Unsubscribe(callbackId);
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Unity.Gs2Account.Model.EzAccount> callback)
        {
            IEnumerator Impl(IFuture<ulong> self)
            {
                var future = ModelFuture();
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                var item = future.Result;
                var callbackId = Subscribe(callback);
                callback.Invoke(item);
                self.OnComplete(callbackId);
            }
            return new Gs2InlineFuture<ulong>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Account.Model.EzAccount> callback)
            #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Account.Model.EzAccount> callback)
            #endif
        {
            var item = await ModelAsync();
            var callbackId = Subscribe(callback);
            callback.Invoke(item);
            return callbackId;
        }
        #endif

    }
}
