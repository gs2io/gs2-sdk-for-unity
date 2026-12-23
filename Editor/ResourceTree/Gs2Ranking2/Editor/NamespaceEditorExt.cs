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

namespace Gs2.Editor.ResourceTree.Gs2Ranking2.Editor
{
    public static class NamespaceEditorExt
    {
        public static void OnGUI(Gs2.Gs2Ranking2.Model.Namespace item) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("NamespaceId", item.NamespaceId);
            EditorGUILayout.TextField("Name", item.Name);
            EditorGUILayout.TextField("Description", item.Description);
            if (item.TransactionSettingV2 == null) {
                EditorGUILayout.TextField("TransactionSettingV2", "");
            }
            else {
                EditorGUILayout.LabelField("TransactionSettingV2");
                EditorGUI.indentLevel++;
                TransactionSettingV2EditorExt.OnGUI(item.TransactionSettingV2);
                EditorGUI.indentLevel--;
            }
            if (item.PutGlobalRankingScoreScript == null) {
                EditorGUILayout.TextField("PutGlobalRankingScoreScript", "");
            }
            else {
                EditorGUILayout.LabelField("PutGlobalRankingScoreScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.PutGlobalRankingScoreScript);
                EditorGUI.indentLevel--;
            }
            if (item.PutClusterRankingScoreScript == null) {
                EditorGUILayout.TextField("PutClusterRankingScoreScript", "");
            }
            else {
                EditorGUILayout.LabelField("PutClusterRankingScoreScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.PutClusterRankingScoreScript);
                EditorGUI.indentLevel--;
            }
            if (item.PutSubscribeRankingScoreScript == null) {
                EditorGUILayout.TextField("PutSubscribeRankingScoreScript", "");
            }
            else {
                EditorGUILayout.LabelField("PutSubscribeRankingScoreScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.PutSubscribeRankingScoreScript);
                EditorGUI.indentLevel--;
            }
            if (item.LogSetting == null) {
                EditorGUILayout.TextField("LogSetting", "");
            }
            else {
                EditorGUILayout.LabelField("LogSetting");
                EditorGUI.indentLevel++;
                LogSettingEditorExt.OnGUI(item.LogSetting);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.TextField("CreatedAt", UnixTime.FromUnixTime(item.CreatedAt ?? 0).ToString(CultureInfo.CurrentUICulture));
            EditorGUILayout.TextField("UpdatedAt", UnixTime.FromUnixTime(item.UpdatedAt ?? 0).ToString(CultureInfo.CurrentUICulture));
            EditorGUILayout.TextField("Revision", item.Revision?.ToString());
            EditorGUI.EndDisabledGroup();
        }
    }
}