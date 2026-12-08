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
using Gs2.Gs2Mission.Domain.Iterator;
using Gs2.Gs2Mission.Request;
using Gs2.Gs2Mission.Result;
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

namespace Gs2.Unity.Gs2Mission.Domain.Model
{

    public partial class EzCompleteGameSessionDomain {
        private readonly Gs2.Gs2Mission.Domain.Model.CompleteAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public Gs2.Unity.Core.Model.EzAcquireAction[] RevertAcquireActions => _domain.RevertAcquireActions.Select(Gs2.Unity.Core.Model.EzAcquireAction.FromModel).ToArray();
        public Gs2.Unity.Gs2Mission.Model.EzCompletedMissionTask[] NewlyCompletedMissionTasks => _domain.NewlyCompletedMissionTasks.Select(Gs2.Unity.Gs2Mission.Model.EzCompletedMissionTask.FromModel).ToArray();
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;
        public string MissionGroupName => _domain?.MissionGroupName;

        public EzCompleteGameSessionDomain(
            Gs2.Gs2Mission.Domain.Model.CompleteAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ReceiveRewardsFuture.")]
        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewards(
            string missionTaskName,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            return ReceiveRewardsFuture(
                missionTaskName,
                config,
                speculativeExecute,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardsFuture(
            string missionTaskName,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Domain.EzTransactionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.CompleteFuture(
                        new CompleteRequest()
                            .WithMissionTaskName(missionTaskName)
                            .WithConfig(config?.Select(v => v.ToModel()).ToArray())
                            .WithDuplicationAvoider(duplicationAvoider),
                        speculativeExecute
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(future.Result == null ? null : new Gs2.Unity.Core.Domain.EzTransactionDomain(future.Result));
            }
            return new Gs2InlineFuture<Gs2.Unity.Core.Domain.EzTransactionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardsAsync(
            #else
        public async Task<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardsAsync(
            #endif
            string missionTaskName,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.CompleteAsync(
                    new CompleteRequest()
                        .WithMissionTaskName(missionTaskName)
                        .WithConfig(config?.Select(v => v.ToModel()).ToArray())
                        .WithDuplicationAvoider(duplicationAvoider),
                    speculativeExecute
                )
            );
            return result == null ? null : new Gs2.Unity.Core.Domain.EzTransactionDomain(result);
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to BatchReceiveRewardsFuture.")]
        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> BatchReceiveRewards(
            string[] missionTaskNames,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            return BatchReceiveRewardsFuture(
                missionTaskNames,
                config,
                speculativeExecute,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> BatchReceiveRewardsFuture(
            string[] missionTaskNames,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Domain.EzTransactionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.BatchFuture(
                        new BatchCompleteRequest()
                            .WithMissionTaskNames(missionTaskNames)
                            .WithConfig(config?.Select(v => v.ToModel()).ToArray())
                            .WithDuplicationAvoider(duplicationAvoider),
                        speculativeExecute
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(future.Result == null ? null : new Gs2.Unity.Core.Domain.EzTransactionDomain(future.Result));
            }
            return new Gs2InlineFuture<Gs2.Unity.Core.Domain.EzTransactionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Core.Domain.EzTransactionDomain> BatchReceiveRewardsAsync(
            #else
        public async Task<Gs2.Unity.Core.Domain.EzTransactionDomain> BatchReceiveRewardsAsync(
            #endif
            string[] missionTaskNames,
            Gs2.Unity.Gs2Mission.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.BatchAsync(
                    new BatchCompleteRequest()
                        .WithMissionTaskNames(missionTaskNames)
                        .WithConfig(config?.Select(v => v.ToModel()).ToArray())
                        .WithDuplicationAvoider(duplicationAvoider),
                    speculativeExecute
                )
            );
            return result == null ? null : new Gs2.Unity.Core.Domain.EzTransactionDomain(result);
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to EvaluateCompleteFuture.")]
        public IFuture<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain> EvaluateComplete(
            string duplicationAvoider = null
        )
        {
            return EvaluateCompleteFuture(
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain> EvaluateCompleteFuture(
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.EvaluateFuture(
                        new EvaluateCompleteRequest()
                            .WithDuplicationAvoider(duplicationAvoider)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(new Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain(
                    future.Result,
                    this._gameSession,
                    this._connection
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain> EvaluateCompleteAsync(
            #else
        public async Task<Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain> EvaluateCompleteAsync(
            #endif
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.EvaluateAsync(
                    new EvaluateCompleteRequest()
                        .WithDuplicationAvoider(duplicationAvoider)
                )
            );
            return new Gs2.Unity.Gs2Mission.Domain.Model.EzCompleteGameSessionDomain(
                result,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ModelFuture.")]
        public IFuture<Gs2.Unity.Gs2Mission.Model.EzComplete> Model()
        {
            return ModelFuture();
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2Mission.Model.EzComplete> ModelAsync()
            #else
        public async Task<Gs2.Unity.Gs2Mission.Model.EzComplete> ModelAsync()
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
            return Gs2.Unity.Gs2Mission.Model.EzComplete.FromModel(
                item
            );
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public IFuture<Gs2.Unity.Gs2Mission.Model.EzComplete> ModelFuture()
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2Mission.Model.EzComplete> self)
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
                self.OnComplete(Gs2.Unity.Gs2Mission.Model.EzComplete.FromModel(
                    item
                ));
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2Mission.Model.EzComplete>(Impl);
        }
        #endif

        public void Invalidate()
        {
            this._domain.Invalidate();
        }

        public ulong Subscribe(Action<Gs2.Unity.Gs2Mission.Model.EzComplete> callback)
        {
            return this._domain.Subscribe(item => {
                callback.Invoke(item == null ? null : Gs2.Unity.Gs2Mission.Model.EzComplete.FromModel(
                    item
                ));
            });
        }

        public void Unsubscribe(ulong callbackId)
        {
            this._domain.Unsubscribe(callbackId);
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Future<ulong> SubscribeWithInitialCallFuture(Action<Gs2.Unity.Gs2Mission.Model.EzComplete> callback)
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
        public async UniTask<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Mission.Model.EzComplete> callback)
            #else
        public async Task<ulong> SubscribeWithInitialCallAsync(Action<Gs2.Unity.Gs2Mission.Model.EzComplete> callback)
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
