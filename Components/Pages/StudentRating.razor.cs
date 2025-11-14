using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Components.Pages
{
    public partial class StudentRating
    {
        private List<Student> students = new List<Student>();

        protected override async Task OnInitializedAsync()
        {
            students = await DbContext.Students
                .Include(s => s.Ratings)
                    .ThenInclude(r => r.Subject)
                .ToListAsync();
        }
    }
}
