using Microsoft.AspNetCore.Authorization;
namespace WebApp_UnderTheHood.Authorization
{
    public class HRManagerProbationRequirement : IAuthorizationRequirement
    {
        public HRManagerProbationRequirement(int probationmonths)
        {
            ProbationMonths = probationmonths;
        }
       public int ProbationMonths { get; }
    }
    public class HRManagerProbationReuirementHandler : AuthorizationHandler<HRManagerProbationRequirement>
    {        
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HRManagerProbationRequirement requirement)
        {
       if (!context.User.HasClaim(c => c.Type == "EmploymentDate"))
             return Task.CompletedTask;

       if (DateTime.TryParse(context.User.FindFirst(c => c.Type == "EmploymentDate")?.Value, out DateTime employmentDate))
            {
               var period =DateTime.Now - employmentDate;
                if (period.Days > 30 * requirement.ProbationMonths)
                    context.Succeed(requirement);
             }
            return Task.CompletedTask;
        }
    }
}
