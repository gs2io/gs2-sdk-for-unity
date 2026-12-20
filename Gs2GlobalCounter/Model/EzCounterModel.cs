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
	public class EzCounterModel
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string CounterModelId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string Name;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string Metadata;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long PerUserLimit;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string ScheduleEventId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterReward> Rewards;

        public Gs2.Gs2GlobalCounter.Model.CounterModel ToModel()
        {
            return new Gs2.Gs2GlobalCounter.Model.CounterModel {
                CounterModelId = CounterModelId,
                Name = Name,
                Metadata = Metadata,
                PerUserLimit = PerUserLimit,
                ScheduleEventId = ScheduleEventId,
                Rewards = Rewards?.Select(v => {
                    return v.ToModel();
                }).ToArray(),
            };
        }

        public static EzCounterModel FromModel(Gs2.Gs2GlobalCounter.Model.CounterModel model)
        {
            return new EzCounterModel {
                CounterModelId = model.CounterModelId == null ? null : model.CounterModelId,
                Name = model.Name == null ? null : model.Name,
                Metadata = model.Metadata == null ? null : model.Metadata,
                PerUserLimit = model.PerUserLimit ?? 0,
                ScheduleEventId = model.ScheduleEventId == null ? null : model.ScheduleEventId,
                Rewards = model.Rewards == null ? new List<Gs2.Unity.Gs2GlobalCounter.Model.EzCounterReward>() : model.Rewards.Select(v => {
                    return Gs2.Unity.Gs2GlobalCounter.Model.EzCounterReward.FromModel(v);
                }).ToList(),
            };
        }
    }
}