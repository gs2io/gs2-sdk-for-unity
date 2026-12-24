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

using System;
using Gs2.Gs2Account.Model;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
#endif

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2Account.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	public class EzTakeOver
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string UserId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public int Type;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string UserIdentifier;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public bool Revocable;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long CreatedAt;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long ExpiresAt;

        public Gs2.Gs2Account.Model.TakeOver ToModel()
        {
            return new Gs2.Gs2Account.Model.TakeOver {
                UserId = UserId,
                Type = Type,
                UserIdentifier = UserIdentifier,
                Revocable = Revocable,
                CreatedAt = CreatedAt,
                ExpiresAt = ExpiresAt,
            };
        }

        public static EzTakeOver FromModel(Gs2.Gs2Account.Model.TakeOver model)
        {
            return new EzTakeOver {
                UserId = model.UserId == null ? null : model.UserId,
                Type = model.Type ?? 0,
                UserIdentifier = model.UserIdentifier == null ? null : model.UserIdentifier,
                Revocable = model.Revocable ?? false,
                CreatedAt = model.CreatedAt ?? 0,
                ExpiresAt = model.ExpiresAt ?? 0,
            };
        }
    }
}