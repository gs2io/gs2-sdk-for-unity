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
using Gs2.Gs2Experience.Model;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
#endif

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2Experience.Model
{

#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	public class EzStatus
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string ExperienceName;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string PropertyId;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long ExperienceValue;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long RankValue;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long RankCapValue;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long EffectiveRankValue;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long NextRankUpExperienceValue;

        public Gs2.Gs2Experience.Model.Status ToModel()
        {
            return new Gs2.Gs2Experience.Model.Status {
                ExperienceName = ExperienceName,
                PropertyId = PropertyId,
                ExperienceValue = ExperienceValue,
                RankValue = RankValue,
                RankCapValue = RankCapValue,
                EffectiveRankValue = EffectiveRankValue,
                NextRankUpExperienceValue = NextRankUpExperienceValue,
            };
        }

        public static EzStatus FromModel(Gs2.Gs2Experience.Model.Status model)
        {
            return new EzStatus {
                ExperienceName = model.ExperienceName == null ? null : model.ExperienceName,
                PropertyId = model.PropertyId == null ? null : model.PropertyId,
                ExperienceValue = model.ExperienceValue ?? 0,
                RankValue = model.RankValue ?? 0,
                RankCapValue = model.RankCapValue ?? 0,
                EffectiveRankValue = model.EffectiveRankValue ?? 0,
                NextRankUpExperienceValue = model.NextRankUpExperienceValue ?? 0,
            };
        }
    }
}