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
// ReSharper disable InconsistentNaming
// ReSharper disable Unity.NoNullPropagation

#pragma warning disable CS0109 // Member does not hide an inherited member; new keyword is not required
#pragma warning disable CS0108, CS0114

#if UNITY_INCLUDE_TESTS
using UnityEditor;
#endif
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace Gs2.Unity.Gs2GlobalCounter.ScriptableObject
{
    [CreateAssetMenu(fileName = "OwnReceivedReward", menuName = "Game Server Services/Gs2GlobalCounter/OwnReceivedReward")]
    public class OwnReceivedReward : UnityEngine.ScriptableObject
    {
        public Namespace Namespace;
        public string counterName;
        public string targetId;
        public long season;

        public string NamespaceName => this.Namespace.NamespaceName;
        public string CounterName => this.counterName;
        public string TargetId => this.targetId;
        public long Season => this.season;

#if UNITY_INCLUDE_TESTS
        public static OwnReceivedReward Load(
            string assetPath
        )
        {
            return Instantiate(
                AssetDatabase.LoadAssetAtPath<OwnReceivedReward>(assetPath)
            );
        }
#endif
        public static OwnReceivedReward New(
            Namespace @namespace,
            string counterName,
            string targetId,
            long season
        )
        {
            var instance = CreateInstance<OwnReceivedReward>();
            instance.name = "Runtime";
            instance.Namespace = @namespace;
            instance.counterName = counterName;
            instance.targetId = targetId;
            instance.season = season;
            return instance;
        }
        public OwnReceivedReward Clone()
        {
            var instance = CreateInstance<OwnReceivedReward>();
            instance.name = "Runtime";
            instance.Namespace = Namespace;
            instance.counterName = counterName;
            instance.targetId = targetId;
            instance.season = season;
            return instance;
        }
    }
}