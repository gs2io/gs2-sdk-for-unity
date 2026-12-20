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
	public class EzCounterReward
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long Threshold;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<Gs2.Unity.Core.Model.EzAcquireAction> AcquireActions;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long MinimumContribution;

        public Gs2.Gs2GlobalCounter.Model.CounterReward ToModel()
        {
            return new Gs2.Gs2GlobalCounter.Model.CounterReward {
                Threshold = Threshold,
                AcquireActions = AcquireActions?.Select(v => {
                    return v.ToModel();
                }).ToArray(),
                MinimumContribution = MinimumContribution,
            };
        }

        public static EzCounterReward FromModel(Gs2.Gs2GlobalCounter.Model.CounterReward model)
        {
            return new EzCounterReward {
                Threshold = model.Threshold ?? 0,
                AcquireActions = model.AcquireActions == null ? new List<Gs2.Unity.Core.Model.EzAcquireAction>() : model.AcquireActions.Select(v => {
                    return Gs2.Unity.Core.Model.EzAcquireAction.FromModel(v);
                }).ToList(),
                MinimumContribution = model.MinimumContribution ?? 0,
            };
        }
    }
}