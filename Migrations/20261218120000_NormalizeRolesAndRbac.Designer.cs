using HospitalMS.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalMS.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261218120000_NormalizeRolesAndRbac")]
    partial class NormalizeRolesAndRbac
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            // Intentionally minimal: this migration only normalizes data (role strings).
            // The model snapshot remains authoritative.
        }
    }
}
