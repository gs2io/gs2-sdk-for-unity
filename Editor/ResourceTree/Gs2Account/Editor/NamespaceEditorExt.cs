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

namespace Gs2.Editor.ResourceTree.Gs2Account.Editor
{
    public static class NamespaceEditorExt
    {
        public static void OnGUI(Gs2.Gs2Account.Model.Namespace item) {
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
            EditorGUILayout.TextField("ChangePasswordIfTakeOver", item.ChangePasswordIfTakeOver?.ToString());
            EditorGUILayout.TextField("DifferentUserIdForLoginAndDataRetention", item.DifferentUserIdForLoginAndDataRetention?.ToString());
            if (item.CreateAccountScript == null) {
                EditorGUILayout.TextField("CreateAccountScript", "");
            }
            else {
                EditorGUILayout.LabelField("CreateAccountScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.CreateAccountScript);
                EditorGUI.indentLevel--;
            }
            if (item.AuthenticationScript == null) {
                EditorGUILayout.TextField("AuthenticationScript", "");
            }
            else {
                EditorGUILayout.LabelField("AuthenticationScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.AuthenticationScript);
                EditorGUI.indentLevel--;
            }
            if (item.CreateTakeOverScript == null) {
                EditorGUILayout.TextField("CreateTakeOverScript", "");
            }
            else {
                EditorGUILayout.LabelField("CreateTakeOverScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.CreateTakeOverScript);
                EditorGUI.indentLevel--;
            }
            if (item.DoTakeOverScript == null) {
                EditorGUILayout.TextField("DoTakeOverScript", "");
            }
            else {
                EditorGUILayout.LabelField("DoTakeOverScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.DoTakeOverScript);
                EditorGUI.indentLevel--;
            }
            if (item.BanScript == null) {
                EditorGUILayout.TextField("BanScript", "");
            }
            else {
                EditorGUILayout.LabelField("BanScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.BanScript);
                EditorGUI.indentLevel--;
            }
            if (item.UnBanScript == null) {
                EditorGUILayout.TextField("UnBanScript", "");
            }
            else {
                EditorGUILayout.LabelField("UnBanScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.UnBanScript);
                EditorGUI.indentLevel--;
            }
            if (item.AccountDeletionSetting == null) {
                EditorGUILayout.TextField("AccountDeletionSetting", "");
            }
            else {
                EditorGUILayout.LabelField("AccountDeletionSetting");
                EditorGUI.indentLevel++;
                AccountDeletionSettingEditorExt.OnGUI(item.AccountDeletionSetting);
                EditorGUI.indentLevel--;
            }
            if (item.RequestDeletionScript == null) {
                EditorGUILayout.TextField("RequestDeletionScript", "");
            }
            else {
                EditorGUILayout.LabelField("RequestDeletionScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.RequestDeletionScript);
                EditorGUI.indentLevel--;
            }
            if (item.CancelDeletionScript == null) {
                EditorGUILayout.TextField("CancelDeletionScript", "");
            }
            else {
                EditorGUILayout.LabelField("CancelDeletionScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.CancelDeletionScript);
                EditorGUI.indentLevel--;
            }
            if (item.ExecuteDeletionScript == null) {
                EditorGUILayout.TextField("ExecuteDeletionScript", "");
            }
            else {
                EditorGUILayout.LabelField("ExecuteDeletionScript");
                EditorGUI.indentLevel++;
                ScriptSettingEditorExt.OnGUI(item.ExecuteDeletionScript);
                EditorGUI.indentLevel--;
            }
            if (item.RevocationSetting == null) {
                EditorGUILayout.TextField("RevocationSetting", "");
            }
            else {
                EditorGUILayout.LabelField("RevocationSetting");
                EditorGUI.indentLevel++;
                RevocationSettingEditorExt.OnGUI(item.RevocationSetting);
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