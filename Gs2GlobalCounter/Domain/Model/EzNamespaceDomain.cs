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
#pragma warning disable CS0169, CS0168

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

    public partial class EzNamespaceDomain {
        private readonly Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain _domain;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public string? Status => _domain.Status;
        public string? Url => _domain.Url;
        public string? UploadToken => _domain.UploadToken;
        public string? UploadUrl => _domain.UploadUrl;
        public string? NextPageToken => _domain.NextPageToken;
        public string NamespaceName => _domain?.NamespaceName;

        public EzNamespaceDomain(
            Gs2.Gs2GlobalCounter.Domain.Model.NamespaceDomain domain,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        [Obsolete("The name has been changed to GetCountersFuture.")]
        public IFuture<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]> GetCounters(
            string counterName,
            string[] targetIds,
            long? season = null
        )
        {
            return GetCountersFuture(
                counterName,
                targetIds,
                season
            );
        }

        public IFuture<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]> GetCountersFuture(
            string counterName,
            string[] targetIds,
            long? season = null
        )
        {
            IEnumerator Impl(Gs2Future<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]> self)
            {
                var future = this._connection.RunFuture(
                    null,
                    () => this._domain.GetCountersFuture(
                        new GetCountersRequest()
                            .WithCounterName(counterName)
                            .WithTargetIds(targetIds)
                            .WithSeason(season)
                    )
                );
                yield return future;
                if (future.Error != null) {
                    self.OnError(future.Error);
                    yield break;
                }
                self.OnComplete(future.Result.Select(v => new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain(
                    v,
                    this._connection
                )).ToArray());
            }
            return new Gs2InlineFuture<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]>(Impl);
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if UNITY_2017_1_OR_NEWER
        public async UniTask<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]> GetCountersAsync(
            #else
        public async Task<Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain[]> GetCountersAsync(
            #endif
            string counterName,
            string[] targetIds,
            long? season = null
        ) {
            var result = await this._connection.RunAsync(
                null,
                () => this._domain.GetCountersAsync(
                    new GetCountersRequest()
                        .WithCounterName(counterName)
                        .WithTargetIds(targetIds)
                        .WithSeason(season)
                )
            );
            return result.Select(v => new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain(
                v,
                this._connection
            )).ToArray();
        }
        #endif

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel> CounterModels(
        )
        {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Iterator.EzListCounterModelsIterator(
                this._domain,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel> CounterModelsAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel>(async (writer, token) =>
            {
                var it = _domain.CounterModelsAsync(
                ).GetAsyncEnumerator();
                try
                {
                    while(
                        await this._connection.RunIteratorAsync(
                            null,
                            async () =>
                            {
                                return await it.MoveNextAsync();
                            },
                            () => {
                                it = _domain.CounterModelsAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel> CounterModelsAsync(
        )
        {
            var it = _domain.CounterModelsAsync(
            ).GetAsyncEnumerator();
            try
            {
                while(
                    await this._connection.RunIteratorAsync(
                        null,
                        async () =>
                        {
                            return await it.MoveNextAsync();
                        },
                        () => {
                            it = _domain.CounterModelsAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeCounterModels(
            Action<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel[]> callback
        ) {
            return this._domain.SubscribeCounterModels(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2GlobalCounter.Model.EzCounterModel.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeCounterModels(
            ulong callbackId
        ) {
            this._domain.UnsubscribeCounterModels(
                callbackId
            );
        }

        public void InvalidateCounterModels(
        ) {
            this._domain.InvalidateCounterModels(
            );
        }

        public Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterModelDomain CounterModel(
            string counterName
        ) {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterModelDomain(
                _domain.CounterModel(
                    counterName
                ),
                this._connection
            );
        }

        public Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain Counter(
            string counterName,
            string targetId,
            long season
        ) {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzCounterDomain(
                _domain.Counter(
                    counterName,
                    targetId,
                    season
                ),
                this._connection
            );
        }

        public Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzUserDomain User(
            string userId
        ) {
            return new Gs2.Unity.Gs2GlobalCounter.Domain.Model.EzUserDomain(
                _domain.User(
                    userId
                ),
                this._connection
            );
        }

        public EzUserGameSessionDomain Me(
            Gs2.Unity.Util.IGameSession gameSession
        ) {
            return new EzUserGameSessionDomain(
                _domain.AccessToken(
                    gameSession.AccessToken
                ),
                gameSession,
                this._connection
            );
        }

    }
}
