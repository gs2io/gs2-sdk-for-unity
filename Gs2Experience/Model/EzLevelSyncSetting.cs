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
	public class EzLevelSyncSetting
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public int SourceCount;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public int InitialCapacity;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public int MaxCapacity;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public string ExceedRankCap;

        public Gs2.Gs2Experience.Model.LevelSyncSetting ToModel()
        {
            return new Gs2.Gs2Experience.Model.LevelSyncSetting {
                SourceCount = SourceCount,
                InitialCapacity = InitialCapacity,
                MaxCapacity = MaxCapacity,
                ExceedRankCap = ExceedRankCap,
            };
        }

        public static EzLevelSyncSetting FromModel(Gs2.Gs2Experience.Model.LevelSyncSetting model)
        {
            return new EzLevelSyncSetting {
                SourceCount = model.SourceCount ?? 0,
                InitialCapacity = model.InitialCapacity ?? 0,
                MaxCapacity = model.MaxCapacity ?? 0,
                ExceedRankCap = model.ExceedRankCap == null ? null : model.ExceedRankCap,
            };
        }
    }
}