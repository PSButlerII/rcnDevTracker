// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using ReconDevTrack.NeutrinoApi;

namespace ReconDevTrack.Areas.Identity.Pages.Account
{
    internal class UsernameValidator
    { 

        internal bool IsValidUsername(string username)
        {
            BadWordFilter badWordFilter = new BadWordFilter();
            return badWordFilter.ExecRequest(username);
            
        }
    }
}