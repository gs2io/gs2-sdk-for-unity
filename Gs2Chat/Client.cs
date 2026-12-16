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

using Gs2.Gs2Chat;
using Gs2.Unity.Gs2Chat.Model;
using Gs2.Unity.Gs2Chat.Result;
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
namespace Gs2.Unity.Gs2Chat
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
		private readonly Gs2ChatWebSocketClient _client;
		private readonly Gs2ChatRestClient _restClient;

		public Client(Gs2.Unity.Util.Gs2Connection connection)
		{
			_connection = connection;
			_client = new Gs2ChatWebSocketClient(connection.WebSocketSession);
            _restClient = new Gs2ChatRestClient(connection.RestSession);
		}

        public IEnumerator CreateRoom(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzCreateRoomResult>> callback,
		        IGameSession session,
                string namespaceName,
                string name = null,
                string metadata = null,
                string password = null,
                List<string> whiteListUserIds = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.CreateRoom(
                    new Gs2.Gs2Chat.Request.CreateRoomRequest()
                        .WithNamespaceName(namespaceName)
                        .WithName(name)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithMetadata(metadata)
                        .WithPassword(password)
                        .WithWhiteListUserIds(whiteListUserIds?.Select(v => {
                            return v;
                        }).ToArray()),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzCreateRoomResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzCreateRoomResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator DeleteRoom(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzDeleteRoomResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DeleteRoom(
                    new Gs2.Gs2Chat.Request.DeleteRoomRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzDeleteRoomResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzDeleteRoomResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetRoom(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetRoomResult>> callback,
                string namespaceName,
                string roomName = null
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _restClient.GetRoom(
                    new Gs2.Gs2Chat.Request.GetRoomRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetRoomResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzGetRoomResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetMessage(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetMessageResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName,
                string messageName = null,
                string password = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.GetMessage(
                    new Gs2.Gs2Chat.Request.GetMessageRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithMessageName(messageName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithPassword(password),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetMessageResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzGetMessageResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListLatestMessages(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListLatestMessagesResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName = null,
                int? limit = null,
                string password = null,
                int? category = null,
                string pageToken = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribeLatestMessages(
                    new Gs2.Gs2Chat.Request.DescribeLatestMessagesRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithLimit(limit)
                        .WithPassword(password)
                        .WithCategory(category)
                        .WithPageToken(pageToken),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListLatestMessagesResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzListLatestMessagesResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListMessages(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListMessagesResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName = null,
                long? startAt = null,
                int? limit = null,
                string password = null,
                int? category = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribeMessages(
                    new Gs2.Gs2Chat.Request.DescribeMessagesRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithStartAt(startAt)
                        .WithLimit(limit)
                        .WithPassword(password)
                        .WithCategory(category),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListMessagesResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzListMessagesResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator Post(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzPostResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName,
                string metadata,
                int? category = null,
                string password = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.Post(
                    new Gs2.Gs2Chat.Request.PostRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithCategory(category)
                        .WithMetadata(metadata)
                        .WithPassword(password),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzPostResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzPostResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListSubscribeRooms(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListSubscribeRoomsResult>> callback,
		        IGameSession session,
                string namespaceName,
                string pageToken = null,
                int? limit = null,
                string roomNamePrefix = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribeSubscribes(
                    new Gs2.Gs2Chat.Request.DescribeSubscribesRequest()
                        .WithNamespaceName(namespaceName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithPageToken(pageToken)
                        .WithLimit(limit)
                        .WithRoomNamePrefix(roomNamePrefix),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListSubscribeRoomsResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzListSubscribeRoomsResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator Subscribe(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzSubscribeResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName,
                List<Gs2.Unity.Gs2Chat.Model.EzNotificationType> notificationTypes = null,
                string password = null,
                Gs2.Unity.Gs2Chat.Model.EzTimeSpan ttl = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.Subscribe(
                    new Gs2.Gs2Chat.Request.SubscribeRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithNotificationTypes(notificationTypes?.Select(v => {
                            return v?.ToModel();
                        }).ToArray())
                        .WithPassword(password)
                        .WithTtl(ttl?.ToModel()),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzSubscribeResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzSubscribeResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator Unsubscribe(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzUnsubscribeResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.Unsubscribe(
                    new Gs2.Gs2Chat.Request.UnsubscribeRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzUnsubscribeResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzUnsubscribeResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator UpdateSubscribeSetting(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzUpdateSubscribeSettingResult>> callback,
		        IGameSession session,
                string namespaceName,
                string roomName,
                List<Gs2.Unity.Gs2Chat.Model.EzNotificationType> notificationTypes = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _client.UpdateNotificationType(
                    new Gs2.Gs2Chat.Request.UpdateNotificationTypeRequest()
                        .WithNamespaceName(namespaceName)
                        .WithRoomName(roomName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithNotificationTypes(notificationTypes?.Select(v => {
                            return v?.ToModel();
                        }).ToArray()),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzUpdateSubscribeSettingResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzUpdateSubscribeSettingResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListPostBans(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListPostBansResult>> callback,
		        IGameSession session,
                string namespaceName,
                string pageToken = null,
                int? limit = null
        )
		{
            yield return _connection.Run(
                callback,
		        session,
                cb => _restClient.DescribePostBans(
                    new Gs2.Gs2Chat.Request.DescribePostBansRequest()
                        .WithNamespaceName(namespaceName)
                        .WithAccessToken(session.AccessToken.Token)
                        .WithContextStack(_connection.RestSession.DefaultContextStack)
                        .WithPageToken(pageToken)
                        .WithLimit(limit),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListPostBansResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzListPostBansResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator GetCategoryModel(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetCategoryModelResult>> callback,
                string namespaceName,
                int category
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _client.GetCategoryModel(
                    new Gs2.Gs2Chat.Request.GetCategoryModelRequest()
                        .WithNamespaceName(namespaceName)
                        .WithCategory(category),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzGetCategoryModelResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzGetCategoryModelResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}

        public IEnumerator ListCategoryModels(
		        UnityAction<AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListCategoryModelsResult>> callback,
                string namespaceName
        )
		{
            yield return _connection.Run(
                callback,
                null,
                cb => _restClient.DescribeCategoryModels(
                    new Gs2.Gs2Chat.Request.DescribeCategoryModelsRequest()
                        .WithNamespaceName(namespaceName),
                    r => cb.Invoke(
                        new AsyncResult<Gs2.Unity.Gs2Chat.Result.EzListCategoryModelsResult>(
                            r.Result == null ? null : Gs2.Unity.Gs2Chat.Result.EzListCategoryModelsResult.FromModel(r.Result),
                            r.Error
                        )
                    )
                )
            );
		}
    }
}