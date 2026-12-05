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

using Gs2.Gs2Inventory.Model;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Gs2.Util.LitJson;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.Scripting;
#endif

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2Inventory.Result
{
#if UNITY_2017_1_OR_NEWER
	[Preserve]
#endif
	[System.Serializable]
	[SuppressMessage("ReSharper", "InconsistentNaming")]
	public class EzConsumeResult
	{
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<Gs2.Unity.Gs2Inventory.Model.EzItemSet> Items;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public Gs2.Unity.Gs2Inventory.Model.EzItemModel ItemModel;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public Gs2.Unity.Gs2Inventory.Model.EzInventory Inventory;
#if UNITY_2017_1_OR_NEWER
		[SerializeField]
#endif
		public List<Gs2.Unity.Core.Model.EzAcquireAction> RevertAcquireActions;

        public static EzConsumeResult FromModel(Gs2.Gs2Inventory.Result.ConsumeItemSetResult model)
        {
            return new EzConsumeResult {
                Items = model.Items == null ? new List<Gs2.Unity.Gs2Inventory.Model.EzItemSet>() : model.Items.Select(v => {
                    return Gs2.Unity.Gs2Inventory.Model.EzItemSet.FromModel(v);
                }).ToList(),
                ItemModel = model.ItemModel == null ? null : Gs2.Unity.Gs2Inventory.Model.EzItemModel.FromModel(model.ItemModel),
                Inventory = model.Inventory == null ? null : Gs2.Unity.Gs2Inventory.Model.EzInventory.FromModel(model.Inventory),
                RevertAcquireActions = model.RevertAcquireActions == null ? new List<Gs2.Unity.Core.Model.EzAcquireAction>() : model.RevertAcquireActions.Select(v => {
                    return Gs2.Unity.Core.Model.EzAcquireAction.FromModel(v);
                }).ToList(),
            };
        }
    }
}