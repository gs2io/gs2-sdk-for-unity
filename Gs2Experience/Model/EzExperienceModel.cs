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
	public class EzExperienceModel
	{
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
		public long DefaultExperience;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long DefaultRankCap;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public long MaxRankCap;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public Gs2.Unity.Gs2Experience.Model.EzThreshold RankThreshold;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public Gs2.Unity.Gs2Experience.Model.EzLevelSyncSetting LevelSync;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<Gs2.Unity.Gs2Experience.Model.EzAcquireActionRate> AcquireActionRates;

        public Gs2.Gs2Experience.Model.ExperienceModel ToModel()
        {
            return new Gs2.Gs2Experience.Model.ExperienceModel {
                Name = Name,
                Metadata = Metadata,
                DefaultExperience = DefaultExperience,
                DefaultRankCap = DefaultRankCap,
                MaxRankCap = MaxRankCap,
                RankThreshold = RankThreshold?.ToModel(),
                LevelSync = LevelSync?.ToModel(),
                AcquireActionRates = AcquireActionRates?.Select(v => {
                    return v.ToModel();
                }).ToArray(),
            };
        }

        public static EzExperienceModel FromModel(Gs2.Gs2Experience.Model.ExperienceModel model)
        {
            return new EzExperienceModel {
                Name = model.Name == null ? null : model.Name,
                Metadata = model.Metadata == null ? null : model.Metadata,
                DefaultExperience = model.DefaultExperience ?? 0,
                DefaultRankCap = model.DefaultRankCap ?? 0,
                MaxRankCap = model.MaxRankCap ?? 0,
                RankThreshold = model.RankThreshold == null ? null : Gs2.Unity.Gs2Experience.Model.EzThreshold.FromModel(model.RankThreshold),
                LevelSync = model.LevelSync == null ? null : Gs2.Unity.Gs2Experience.Model.EzLevelSyncSetting.FromModel(model.LevelSync),
                AcquireActionRates = model.AcquireActionRates == null ? new List<Gs2.Unity.Gs2Experience.Model.EzAcquireActionRate>() : model.AcquireActionRates.Select(v => {
                    return Gs2.Unity.Gs2Experience.Model.EzAcquireActionRate.FromModel(v);
                }).ToList(),
            };
        }
    }
}