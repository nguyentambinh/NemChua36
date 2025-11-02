$classes = @(
    "BLL_HRM_HEALTH.cs",
    "BLL_HRM_INFOR.cs",
    "BLL_HRM_ROOM.cs",
    "BLL_HRM_WORK.cs",
    "BLL_LOG.cs",
    "BLL_PJM_PROJ.cs",
    "BLL_RVM_PROJ.cs",
    "BLL_RVM_SERV.cs",
    "BLL_SIGNIN.cs",
    "BLL_SIGNUP.cs"
)

foreach ($c in $classes) {
    $code = @"
using System;
using System.Data;
using System.Data.SqlClient;

namespace BLL
{
    public class $c
    {
        // TODO: Implement BLL logic for $c
    }
}
"@
    Set-Content -Path "$c.cs" -Value $code
    Write-Host "✅ Created $c.cs"
}
