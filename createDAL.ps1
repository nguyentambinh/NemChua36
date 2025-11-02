$classes = @(
    "Connection",
    "DAL_HRM_HEALTH",
    "DAL_HRM_INFOR",
    "DAL_HRM_ROOM",
    "DAL_HRM_WORK",
    "DAL_LOG",
    "DAL_PJM_PROJ",
    "DAL_RVM_PROJ",
    "DAL_RVM_SERV",
    "DAL_SIGNIN",
    "DAL_SIGNUP"
)

foreach ($c in $classes) {
    $code = @"
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class $c
    {
        // TODO: Implement DAL logic for $c
    }
}
"@
    Set-Content -Path "$c.cs" -Value $code
    Write-Host "✅ Created $c.cs"
}
