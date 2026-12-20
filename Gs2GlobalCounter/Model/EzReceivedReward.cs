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
using Gs2.Gs2GlobalCounter.Model;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
#endif

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2GlobalCounter.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	public class EzReceivedReward
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string CounterName;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string UserId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string TargetId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long Season;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<long> ReceivedThresholds;

        public Gs2.Gs2GlobalCounter.Model.ReceivedReward ToModel()
        {
            return new Gs2.Gs2GlobalCounter.Model.ReceivedReward {
                CounterName = CounterName,
                UserId = UserId,
                TargetId = TargetId,
                Season = Season,
                ReceivedThresholds = ReceivedThresholds?.Select(v => {
                    return v;
                }).ToArray(),
            };
        }

        public static EzReceivedReward FromModel(Gs2.Gs2GlobalCounter.Model.ReceivedReward model)
        {
            return new EzReceivedReward {
                CounterName = model.CounterName == null ? null : model.CounterName,
                UserId = model.UserId == null ? null : model.UserId,
                TargetId = model.TargetId == null ? null : model.TargetId,
                Season = model.Season ?? 0,
                ReceivedThresholds = model.ReceivedThresholds == null ? new List<long>() : model.ReceivedThresholds.Select(v => {
                    return v;
                }).ToList(),
            };
        }
    }
}