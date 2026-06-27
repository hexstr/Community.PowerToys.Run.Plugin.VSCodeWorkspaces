// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Community.PowerToys.Run.Plugin.VSCodeWorkspaces.WorkspacesHelper
{
    public class VSCodeStorageFile
    {
        [JsonPropertyName("openedPathsList")]
        public OpenedPathsList OpenedPathsList { get; set; }

        // vscode v1.75 or later no longer writes openedPathsList here;
        // the known workspaces live under profileAssociations.workspaces (URI -> profile id)
        [JsonPropertyName("profileAssociations")]
        public ProfileAssociations ProfileAssociations { get; set; }
    }

    public class ProfileAssociations
    {
        [JsonPropertyName("workspaces")]
        public Dictionary<string, string> Workspaces { get; set; }
    }
}
