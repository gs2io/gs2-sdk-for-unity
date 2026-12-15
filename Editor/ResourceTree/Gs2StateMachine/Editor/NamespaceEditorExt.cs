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

namespace Gs2.Editor.ResourceTree.Gs2StateMachine.Editor
{
    public static class NamespaceEditorExt
    {
        public static void OnGUI(Gs2.Gs2StateMachine.Model.Namespace item) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("NamespaceId", item.NamespaceId);
            EditorGUILayout.TextField("Name", item.Name);
            EditorGUILayout.TextField("Description", item.Description);
            EditorGUILayout.TextField("SupportSpeculativeExecution", item.SupportSpeculativeExecution);
            if (item.TransactionSettingV2 == null) {
                EditorGUILayout.TextField("TransactionSettingV2", "");
            }
            else {
                EditorGUILayout.LabelField("TransactionSettingV2");
                EditorGUI.indentLevel++;
                TransactionSettingV2EditorExt.OnGUI(item.TransactionSettingV2);
                EditorGUI.indentLevel--;
            }
            if (item.StartScript == null) {
                EditorGUILayout.TextField("StartScript", "");
            }
            else {
                EditorGUILayout.LabelField("StartScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.StartScript);
                EditorGUI.indentLevel--;
            }
            if (item.PassScript == null) {
                EditorGUILayout.TextField("PassScript", "");
            }
            else {
                EditorGUILayout.LabelField("PassScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.PassScript);
                EditorGUI.indentLevel--;
            }
            if (item.ErrorScript == null) {
                EditorGUILayout.TextField("ErrorScript", "");
            }
            else {
                EditorGUILayout.LabelField("ErrorScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.ErrorScript);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.TextField("LowestStateMachineVersion", UnixTime.FromUnixTime(item.LowestStateMachineVersion ?? 0).ToString(CultureInfo.CurrentUICulture));
            EditorGUILayout.TextField("AllowDeleteStatus", item.AllowDeleteStatus?.ToString());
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