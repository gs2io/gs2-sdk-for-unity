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
using Gs2.Gs2GlobalCounter.Domain.Iterator;
using Gs2.Gs2GlobalCounter.Request;
using Gs2.Gs2GlobalCounter.Result;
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

namespace Gs2.Unity.Gs2GlobalCounter.Domain.Model
{

    public partial class EzUserGameSessionDomain {
        private readonly Gs2.Gs2GlobalCounter.Domain.Model.UserAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public Gs2.Unity.Core.Model.EzAcquireAction[] AcquireActions => _domain.AcquireActions.Select(Gs2.Unity.Core.Model.EzAcquireAction.FromModel).ToArray();
        public string? NextPageToken => _domain.NextPageToken;
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;

        public EzUserGameSessionDomain(
            Gs2.Gs2GlobalCounter.Domain.Model.UserAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to ReceiveRewardFuture.")]
        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveReward(
            string counterName,
            long threshold,
            string? targetId = null,
            Gs2.Unity.Gs2GlobalCounter.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            return ReceiveRewardFuture(
                counterName,
                threshold,
                targetId,
                config,
                speculativeExecute,
                duplicationAvoider
            );
        }

        public IFuture<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardFuture(
            string counterName,
            long threshold,
            string? targetId = null,
            Gs2.Unity.Gs2GlobalCounter.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Core.Domain.EzTransactionDomain> self)
            {
                var future = this._connection.RunFuture(
                    this._gameSession,
                    () => this._domain.ReceiveRewardFuture(
                        new ReceiveRewardRequest()
                            .WithCounterName(counterName)
                            .WithTargetId(targetId)
                            .WithThreshold(threshold)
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
        public async UniTask<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardAsync(
            #else
        public async Task<Gs2.Unity.Core.Domain.EzTransactionDomain> ReceiveRewardAsync(
            #endif
            string counterName,
            long threshold,
            string? targetId = null,
            Gs2.Unity.Gs2GlobalCounter.Model.EzConfig[] config = null,
            bool speculativeExecute = true,
            string duplicationAvoider = null
        ) {
            var result = await this._connection.RunAsync(
                this._gameSession,
                () => this._domain.ReceiveRewardAsync(
                    new ReceiveRewardRequest()
                        .WithCounterName(counterName)
                        .WithTargetId(targetId)
                        .WithThreshold(threshold)
                        .WithConfig(config?.Select(v => v.ToModel()).ToArray())
                        .WithDuplicationAvoider(duplicationAvoider),
                    speculativeExecute
                )
            );
            return result == null ? null : new Gs2.Unity.Core.Domain.EzTransactionDomain(result);
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2GlobalCounter.Model.EzContribution> Contributions(
            string? counterName = null
        )
        {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Iterator.EzListContributionsIterator(
                this._domain,
                this._gameSession,
                this._connection,
                counterName
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzContribution> ContributionsAsync(
              string? counterName = null
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2GlobalCounter.Model.EzContribution>(async (writer, token) =>
            {
                var it = _domain.ContributionsAsync(
                    counterName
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
                                it = _domain.ContributionsAsync(
                                    counterName
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzContribution.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzContribution> ContributionsAsync(
              string? counterName = null
        )
        {
            var it = _domain.ContributionsAsync(
                counterName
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
                            it = _domain.ContributionsAsync(
                                counterName
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzContribution.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeContributions(
            Action<Gs2.Unity.Gs2GlobalCounter.Model.EzContribution[]> callback,
            string? counterName = null
        ) {
            return this._domain.SubscribeContributions(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2GlobalCounter.Model.EzContribution.FromModel).ToArray());
                },
                counterName
            );
        }

        public void UnsubscribeContributions(
            ulong callbackId,
            string? counterName = null
        ) {
            this._domain.UnsubscribeContributions(
                callbackId,
                counterName
            );
        }

        public void InvalidateContributions(
            string? counterName = null
        ) {
            this._domain.InvalidateContributions(
                counterName
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward> ReceivedRewards(
            string? counterName = null
        )
        {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Iterator.EzListReceivedRewardsIterator(
                this._domain,
                this._gameSession,
                this._connection,
                counterName
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward> ReceivedRewardsAsync(
              string? counterName = null
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward>(async (writer, token) =>
            {
                var it = _domain.ReceivedRewardsAsync(
                    counterName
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
                                it = _domain.ReceivedRewardsAsync(
                                    counterName
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward> ReceivedRewardsAsync(
              string? counterName = null
        )
        {
            var it = _domain.ReceivedRewardsAsync(
                counterName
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
                            it = _domain.ReceivedRewardsAsync(
                                counterName
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeReceivedRewards(
            Action<Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward[]> callback,
            string? counterName = null
        ) {
            return this._domain.SubscribeReceivedRewards(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2GlobalCounter.Model.EzReceivedReward.FromModel).ToArray());
                },
                counterName
            );
        }

        public void UnsubscribeReceivedRewards(
            ulong callbackId,
            string? counterName = null
        ) {
            this._domain.UnsubscribeReceivedRewards(
                callbackId,
                counterName
            );
        }

        public void InvalidateReceivedRewards(
            string? counterName = null
        ) {
            this._domain.InvalidateReceivedRewards(
                counterName
            );
        }

        public Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzContributionGameSessionDomain Contribution(
            string counterName,
            string targetId,
            long season
        ) {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzContributionGameSessionDomain(
                _domain.Contribution(
                    counterName,
                    targetId,
                    season
                ),
                this._gameSession,
                this._connection
            );
        }

        public Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzReceivedRewardGameSessionDomain ReceivedReward(
            string counterName,
            string targetId,
            long season
        ) {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzReceivedRewardGameSessionDomain(
                _domain.ReceivedReward(
                    counterName,
                    targetId,
                    season
                ),
                this._gameSession,
                this._connection
            );
        }

    }
}
