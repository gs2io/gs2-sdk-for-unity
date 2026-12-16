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
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gs2.Core.Model;
using Gs2.Core.Net;
using Gs2.Core.Util;
using Gs2.Gs2Distributor.Domain.Iterator;
using Gs2.Gs2Distributor.Model;
using Gs2.Gs2Distributor.Domain.Model;
using Gs2.Gs2Distributor.Request;
using Gs2.Gs2Distributor.Result;
using Gs2.Gs2Auth.Model;
using Gs2.Util.LitJson;
using Gs2.Core;
using Gs2.Core.Domain;
#if UNITY_2017_1_OR_NEWER
using System.Collections;
using UnityEngine.Events;
using UnityEngine.Scripting;
    #if GS2_ENABLE_UNITASK
using Cysharp.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
    #endif
#else
using System.Threading;
using System.Threading.Tasks;
#endif

namespace Gs2.Unity.Gs2Distributor.Domain
{

    public partial class Gs2Distributor {
        private readonly Gs2.Gs2Distributor.Domain.Gs2Distributor _domain;
        private readonly Gs2.Unity.Util.Gs2Connection _connection;

        public Gs2Distributor(
            Gs2.Gs2Distributor.Domain.Gs2Distributor domain,
            Gs2.Unity.Util.Gs2Connection connection
        ) {
            this._domain = domain;
            this._connection = connection;
        }

        public Gs2.Unity.Gs2Distributor.Domain.Model.EzNamespaceDomain Namespace(
            string namespaceName
        ) {
            return new Gs2.Unity.Gs2Distributor.Domain.Model.EzNamespaceDomain(
                _domain.Namespace(
                    namespaceName
                ),
                this._connection
            );
        }
    #if UNITY_2017_1_OR_NEWER
        public event UnityAction<AutoRunStampSheetNotification> OnAutoRunStampSheetNotification
        {
            add => _domain.OnAutoRunStampSheetNotification += value;
            remove => _domain.OnAutoRunStampSheetNotification -= value;
        }
    #endif
    #if UNITY_2017_1_OR_NEWER
        public event UnityAction<AutoRunTransactionNotification> OnAutoRunTransactionNotification
        {
            add => _domain.OnAutoRunTransactionNotification += value;
            remove => _domain.OnAutoRunTransactionNotification -= value;
        }
    #endif

    #if UNITY_2017_1_OR_NEWER
        public Gs2Future<int> LoadUserDataFuture(
            Gs2.Unity.Util.IGameSession gameSession
        ) {
            return this._domain.LoadUserDataFuture(
                gameSession.AccessToken
            );
        }
    #endif

    #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
        #if UNITY_2017_1_OR_NEWER
        public async UniTask<int> LoadUserDataAsync(
            Gs2.Unity.Util.IGameSession gameSession
        )
        #else
        public async Task<int> LoadUserDataAsync(
            Gs2.Unity.Util.IGameSession gameSession
        )
        #endif
        {
            return await this._domain.LoadUserDataAsync(
                gameSession.AccessToken
            );
        }
    #endif

    #if UNITY_2017_1_OR_NEWER
        public Gs2Future<int> LoadMasterDataFuture(
            Gs2.Unity.Gs2Distributor.Model.EzMasterDataTarget[] targets
        ) {
            return this._domain.LoadMasterDataFuture(
                targets?.Select(v => v.ToModel()).ToArray()
            );
        }
    #endif

    #if !UNITY_2017_1_OR_NEWER || GS2_ENABLE_UNITASK
        #if UNITY_2017_1_OR_NEWER
        public async UniTask<int> LoadMasterDataAsync(
            Gs2.Unity.Gs2Distributor.Model.EzMasterDataTarget[] targets
        )
        #else
        public async Task<int> LoadMasterDataAsync(
            Gs2.Unity.Gs2Distributor.Model.EzMasterDataTarget[] targets
        )
        #endif
        {
            return await this._domain.LoadMasterDataAsync(
                targets?.Select(v => v.ToModel()).ToArray()
            );
        }
    #endif
    }
}
