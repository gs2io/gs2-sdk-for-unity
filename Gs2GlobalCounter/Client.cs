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

using Gs2.Gs2GlobalCounter;
using Gs2.Unity.Gs2GlobalCounter.Model;
using Gs2.Unity.Gs2GlobalCounter.Result;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Gs2.Core;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Unity.Util;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2GlobalCounter
{
	public class DisabledCertificateHandler : CertificateHandler {
		protected override bool ValidateCertificate(byte[] certificateData)
		{
			return true;
		}
	}

	[Preserve]
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	public partial class Client
	{
		private readonly Gs2.Unity.Util.Gs2Connection _connection;
		private readonly Gs2GlobalCounterWebSocketClient _client;
		private readonly Gs2GlobalCounterRestClient _restClient;

		public Client(Gs2.Unity.Util.Gs2Connection connection)
		{
			_connection = connection;
			_client = new Gs2GlobalCounterWebSocketClient(connection.WebSocketSession);
            _restClient = new Gs2GlobalCounterRestClient(connection.RestSession);
		}

        public IEnumerator GetCounter(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterResult>> callback,
                string namespaceName,
                string counterName,
                string targetId = null,
                long? season = null
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _client.GetCounter(
                    new Gs2.Gs2GlobalCounter.Request.GetCounterRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithTargetId(targetId)
                        .WithSeason(season),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetCounters(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCountersResult>> callback,
                string namespaceName,
                string counterName,
                List<string> targetIds,
                long? season = null
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _restClient.GetCounters(
                    new Gs2.Gs2GlobalCounter.Request.GetCountersRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithTargetIds(targetIds?.Select(v => {
                            return v;
                        }).ToArray())
                        .WithSeason(season),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCountersResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzGetCountersResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetContribution(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetContributionResult>> callback,
		        IGameSession session,
                string namespaceName,
                string counterName,
                string targetId = null,
                long? season = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.GetContribution(
                    new Gs2.Gs2GlobalCounter.Request.GetContributionRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithTargetId(targetId)
                        .WithSeason(season)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetContributionResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzGetContributionResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListContributions(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListContributionsResult>> callback,
		        IGameSession session,
                string namespaceName,
                string counterName = null,
                string pageToken = null,
                int? limit = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribeContributions(
                    new Gs2.Gs2GlobalCounter.Request.DescribeContributionsRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithPageToken(pageToken)
                        .WithLimit(limit),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListContributionsResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzListContributionsResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetReceivedReward(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetReceivedRewardResult>> callback,
		        IGameSession session,
                string namespaceName,
                string counterName,
                string targetId = null,
                long? season = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.GetReceivedReward(
                    new Gs2.Gs2GlobalCounter.Request.GetReceivedRewardRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithTargetId(targetId)
                        .WithSeason(season)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetReceivedRewardResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzGetReceivedRewardResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListReceivedRewards(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListReceivedRewardsResult>> callback,
		        IGameSession session,
                string namespaceName,
                string counterName = null,
                string pageToken = null,
                int? limit = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribeReceivedRewards(
                    new Gs2.Gs2GlobalCounter.Request.DescribeReceivedRewardsRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithPageToken(pageToken)
                        .WithLimit(limit),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListReceivedRewardsResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzListReceivedRewardsResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ReceiveReward(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzReceiveRewardResult>> callback,
		        IGameSession session,
                string namespaceName,
                string counterName,
                long threshold,
                string targetId = null,
                List<Gs2.Unity.Gs2GlobalCounter.Model.EzConfig> config = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.ReceiveReward(
                    new Gs2.Gs2GlobalCounter.Request.ReceiveRewardRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName)
                        .WithTargetId(targetId)
                        .WithThreshold(threshold)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithConfig(config?.Select(v => {
                            return v?.ToModel();
                        }).ToArray()),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzReceiveRewardResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzReceiveRewardResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetCounterModel(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterModelResult>> callback,
                string namespaceName,
                string counterName
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _restClient.GetCounterModel(
                    new Gs2.Gs2GlobalCounter.Request.GetCounterModelRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCounterName(counterName),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterModelResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzGetCounterModelResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListCounterModels(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListCounterModelsResult>> callback,
                string namespaceName
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _restClient.DescribeCounterModels(
                    new Gs2.Gs2GlobalCounter.Request.DescribeCounterModelsRequest()
                        .WithNamespaceName(namespaceName),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2GlobalCounter.Result.EzListCounterModelsResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2GlobalCounter.Result.EzListCounterModelsResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}
    }
}