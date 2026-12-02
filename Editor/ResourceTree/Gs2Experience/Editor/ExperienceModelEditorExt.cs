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

using System.Globalization;
using Gs2.Core.Util;
using Gs2.Editor.ResourceTree.Core.Editor;
using UnityEditor;

namespace Gs2.Editor.ResourceTree.Gs2Experience.Editor
{
    public static class ExperienceModelEditorExt
    {
        public static void OnGUI(Gs2.Gs2Experience.Model.ExperienceModel item) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("ExperienceModelId", item.ExperienceModelId);
            EditorGUILayout.TextField("Name", item.Name);
            EditorGUILayout.TextField("Metadata", item.Metadata);
            EditorGUILayout.TextField("DefaultExperience", item.DefaultExperience?.ToString());
            EditorGUILayout.TextField("DefaultRankCap", item.DefaultRankCap?.ToString());
            EditorGUILayout.TextField("MaxRankCap", item.MaxRankCap?.ToString());
            if (item.RankThreshold == null) {
                EditorGUILayout.TextField("RankThreshold", "");
            }
            else {
                EditorGUILayout.LabelField("RankThreshold");
                EditorGUI.indentLevel++;
                ThresholdEditorExt.OnGUI(item.RankThreshold);
                EditorGUI.indentLevel--;
            }
            if (item.LevelSync == null) {
                EditorGUILayout.TextField("LevelSync", "");
            }
            else {
                EditorGUILayout.LabelField("LevelSync");
                EditorGUI.indentLevel++;
                LevelSyncSettingEditorExt.OnGUI(item.LevelSync);
                EditorGUI.indentLevel--;
            }
            EditorGUI.EndDisabledGroup();
        }
    }
}