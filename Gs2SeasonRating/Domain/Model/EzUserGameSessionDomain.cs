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
using Gs2.Gs2SeasonRating.Domain.Iterator;
using Gs2.Gs2SeasonRating.Request;
using Gs2.Gs2SeasonRating.Result;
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

namespace Gs2.Unity.Gs2SeasonRating.Domain.Model
{

    public partial class EzUserGameSessionDomain {
        private readonly Gs2.Gs2SeasonRating.Domain.Model.UserAccessTokenDomain _domain;
        private readonly Gs2.Unity.Util.IGameSession _gameSession;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;
        public string? NextPageToken => _domain.NextPageToken;
        public string NamespaceName => _domain?.NamespaceName;
        public string UserId => _domain?.UserId;

        public EzUserGameSessionDomain(
            Gs2.Gs2SeasonRating.Domain.Model.UserAccessTokenDomain domain,
            Gs2.Unity.Util.IGameSession gameSession,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._gameSession = gameSession;
            this._connection = connection;
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2SeasonRating.Model.EzParticipation> Participations(
        )
        {
            return new Gs2.Unity.Gs2SeasonRating.Domain.Iterator.EzListParticipationsIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2SeasonRating.Model.EzParticipation> ParticipationsAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2SeasonRating.Model.EzParticipation>(async (writer, token) =>
            {
                var it = _domain.ParticipationsAsync(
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
                                it = _domain.ParticipationsAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2SeasonRating.Model.EzParticipation.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2SeasonRating.Model.EzParticipation> ParticipationsAsync(
        )
        {
            var it = _domain.ParticipationsAsync(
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
                            it = _domain.ParticipationsAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2SeasonRating.Model.EzParticipation.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeParticipations(
            Action<Gs2.Unity.Gs2SeasonRating.Model.EzParticipation[]> callback
        ) {
            return this._domain.SubscribeParticipations(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2SeasonRating.Model.EzParticipation.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeParticipations(
            ulong callbackId
        ) {
            this._domain.UnsubscribeParticipations(
                callbackId
            );
        }

        public void InvalidateParticipations(
        ) {
            this._domain.InvalidateParticipations(
            );
        }

        #if UNITY_2017_1_OR_NEWER
        public Gs2Iterator<Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward> ReceivedSeasonRewards(
        )
        {
            return new Gs2.Unity.Gs2SeasonRating.Domain.Iterator.EzListReceivedSeasonRewardsIterator(
                this._domain,
                this._gameSession,
                this._connection
            );
        }
        #endif

        #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
            #if GS2_ENABLE_UNITASK
        public IUniTaskAsyncEnumerable<Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward> ReceivedSeasonRewardsAsync(
        )
        {
            return UniTaskAsyncEnumerable.Create<Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward>(async (writer, token) =>
            {
                var it = _domain.ReceivedSeasonRewardsAsync(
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
                                it = _domain.ReceivedSeasonRewardsAsync(
                                ).GetAsyncEnumerator();
                            }
                        )
                    )
                    {
                        await writer.YieldAsync(it.Current == null ? null : Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward.FromModel(it.Current));
                    }
                }
                finally
                {
                    await it.DisposeAsync();
                }
            });
        }
            #else
        public async IAsyncEnumerable<Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward> ReceivedSeasonRewardsAsync(
        )
        {
            var it = _domain.ReceivedSeasonRewardsAsync(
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
                            it = _domain.ReceivedSeasonRewardsAsync(
                            ).GetAsyncEnumerator();
                        }
                    )
                )
                {
                    yield return it.Current == null ? null : Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward.FromModel(it.Current);
                }
            }
            finally
            {
                await it.DisposeAsync();
            }
        }
            #endif
        #endif

        public ulong SubscribeReceivedSeasonRewards(
            Action<Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward[]> callback
        ) {
            return this._domain.SubscribeReceivedSeasonRewards(
                items => {
                    callback.Invoke(items.Select(Gs2.Unity.Gs2SeasonRating.Model.EzReceivedSeasonReward.FromModel).ToArray());
                }
            );
        }

        public void UnsubscribeReceivedSeasonRewards(
            ulong callbackId
        ) {
            this._domain.UnsubscribeReceivedSeasonRewards(
                callbackId
            );
        }

        public void InvalidateReceivedSeasonRewards(
        ) {
            this._domain.InvalidateReceivedSeasonRewards(
            );
        }

        public Gs2.Unity.Gs2SeasonRating.Domain.Model.EzBallotGameSessionDomain Ballot(
            string seasonName,
            string sessionName,
            int numberOfPlayer,
            string keyId
        ) {
            return new Gs2.Unity.Gs2SeasonRating.Domain.Model.EzBallotGameSessionDomain(
                _domain.Ballot(
                    seasonName,
                    sessionName,
                    numberOfPlayer,
                    keyId
                ),
                this._gameSession,
                this._connection
            );
        }

        public Gs2.Unity.Gs2SeasonRating.Domain.Model.EzParticipationGameSessionDomain Participation(
            string seasonName
        ) {
            return new Gs2.Unity.Gs2SeasonRating.Domain.Model.EzParticipationGameSessionDomain(
                _domain.Participation(
                    seasonName
                ),
                this._gameSession,
                this._connection
            );
        }

        public Gs2.Unity.Gs2SeasonRating.Domain.Model.EzReceivedSeasonRewardGameSessionDomain ReceivedSeasonReward(
            string seasonName
        ) {
            return new Gs2.Unity.Gs2SeasonRating.Domain.Model.EzReceivedSeasonRewardGameSessionDomain(
                _domain.ReceivedSeasonReward(
                    seasonName
                ),
                this._gameSession,
                this._connection
            );
        }

    }
}
