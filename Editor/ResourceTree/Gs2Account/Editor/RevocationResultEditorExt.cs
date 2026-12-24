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
    public static class RevocationResultEditorExt
    {
        public static void OnGUI(Gs2.Gs2Account.Model.RevocationResult item) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextField("RevocationResultId", item.RevocationResultId);
            EditorGUILayout.TextField("ScheduleKey", item.ScheduleKey);
            EditorGUILayout.TextField("UserId", item.UserId);
            EditorGUILayout.TextField("Type", item.Type?.ToString());
            EditorGUILayout.TextField("Trigger", item.Trigger);
            EditorGUILayout.TextField("Status", item.Status);
            EditorGUILayout.TextField("Reason", item.Reason);
            EditorGUILayout.TextField("Attempts", item.Attempts?.ToString());
            EditorGUILayout.TextField("RequestedAt", UnixTime.FromUnixTime(item.RequestedAt ?? 0).ToString(CultureInfo.CurrentUICulture));
            EditorGUILayout.TextField("CreatedAt", UnixTime.FromUnixTime(item.CreatedAt ?? 0).ToString(CultureInfo.CurrentUICulture));
            EditorGUILayout.TextField("Revision", item.Revision?.ToString());
            EditorGUI.EndDisabledGroup();
        }
    }
}