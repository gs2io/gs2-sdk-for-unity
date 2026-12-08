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
using Gs2.Gs2Friend.Domain.Iterator;
using Gs2.Gs2Friend.Request;
using Gs2.Gs2Friend.Result;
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

namespace Gs2.Unity.Gs2Friend.Domain.Model
{

    public partial class EzBlackListGameSessionDomain {
        private readonly Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;

        public EzBlackListGameSessionDomain(
            Gs2.Gs2Friend.Domain.Model.BlackListAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ApplyBlackListFuture.")]
        public IFuture<Gs2.Unity.Core.Gs2Domain> ApplyBlackList(
        )
        {
            return ApplyBlackListFuture(
            );
        }

        public IFuture<Gs2.Unity.Core.Gs2Domain> ApplyBlackListFuture(
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Gs2Domain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.ApplyFuture(
                        new ApplyBlackListRequest()
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
                self.OnComplete(new Gs2.Unity.Core.Gs2Domain(
                    future.Result
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Core.Gs2Domain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Core.Gs2Domain> ApplyBlackListAsync(
            #else
        public async Task<Gs2.Unity.Core.Gs2Domain> ApplyBlackListAsync(
            #endif
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.ApplyAsync(
                    new ApplyBlackListRequest()
                )
            );
            // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
            return new Gs2.Unity.Core.Gs2Domain(result);
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to RegisterBlackListFuture.")]
        public IFuture<Gs2.Unity.Core.Gs2Domain> RegisterBlackList(
            string targetUserId,
            string duplicationAvoider = null
        )
        {
            return RegisterBlackListFuture(
                targetUserId,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Core.Gs2Domain> RegisterBlackListFuture(
            string targetUserId,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Gs2Domain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.RegisterFuture(
                        new RegisterBlackListRequest()
                            .WithTargetUserId(targetUserId)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
                self.OnComplete(new Gs2.Unity.Core.Gs2Domain(
                    future.Result.CreateGs2WithNewContextStack()
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Core.Gs2Domain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Core.Gs2Domain> RegisterBlackListAsync(
            #else
        public async Task<Gs2.Unity.Core.Gs2Domain> RegisterBlackListAsync(
            #endif
            string targetUserId,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.RegisterAsync(
                    new RegisterBlackListRequest()
                        .WithTargetUserId(targetUserId)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
            return new Gs2.Unity.Core.Gs2Domain(result.CreateGs2WithNewContextStack());
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to UnregisterBlackListFuture.")]
        public IFuture<Gs2.Unity.Core.Gs2Domain> UnregisterBlackList(
            string targetUserId,
            string duplicationAvoider = null
        )
        {
            return UnregisterBlackListFuture(
                targetUserId,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Core.Gs2Domain> UnregisterBlackListFuture(
            string targetUserId,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Gs2Domain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.UnregisterFuture(
                        new UnregisterBlackListRequest()
                            .WithTargetUserId(targetUserId)
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
                self.OnComplete(new Gs2.Unity.Core.Gs2Domain(
                    future.Result.CreateGs2WithNewContextStack()
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Core.Gs2Domain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Core.Gs2Domain> UnregisterBlackListAsync(
            #else
        public async Task<Gs2.Unity.Core.Gs2Domain> UnregisterBlackListAsync(
            #endif
            string targetUserId,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.UnregisterAsync(
                    new UnregisterBlackListRequest()
                        .WithTargetUserId(targetUserId)
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            // 新しいコンテキストスタックを既定にした、新しいクライアントを返す。使っているクライアントは変えない
            return new Gs2.Unity.Core.Gs2Domain(result.CreateGs2WithNewContextStack());
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Unity.Gs2Friend.Model.EzBlackList> Model()
        {
            return ModelFuture();
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Friend.Model.EzBlackList> ModelAsync()
            #else
        public async Task<Gs2.Unity.Gs2Friend.Model.EzBlackList> ModelAsync()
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
            return Gs2.Unity.Gs2Friend.Model.EzBlackList.FromModel(
                item
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Unity.Gs2Friend.Model.EzBlackList> ModelFuture()
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Friend.Model.EzBlackList> self)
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
                self.OnComplete(Gs2.Unity.Gs2Friend.Model.EzBlackList.FromModel(
                    item
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Friend.Model.EzBlackList>(Impl);
        }
        #endif

        public void Invalidate()
        {
            this._domain.Invalidate();
        }

        public ulong Subscribe(Action<Gs2.Unity.Gs2Friend.Model.EzBlackList> callback)
        {
            return this._domain.Subscribe(item => {
                callback.Invoke(item == null ? null : Gs2.Unity.Gs2Friend.Model.EzBlackList.FromModel(
                    item
                ));
            });
        }

        public void Unsubscribe(ulong callbackId)
        {
            this._domain.Unsubscribe(callbackId);
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Unity.Gs2Friend.Model.EzBlackList> callback)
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
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Friend.Model.EzBlackList> callback)
            #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Friend.Model.EzBlackList> callback)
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
