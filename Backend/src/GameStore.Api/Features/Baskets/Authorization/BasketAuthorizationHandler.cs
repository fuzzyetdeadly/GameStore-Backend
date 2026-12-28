using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GameStore.Api.Models;
using GameStore.Api.Shared.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace GameStore.Api.Features.Baskets.Authorization;

public class BasketAuthorizationHandler
    : AuthorizationHandler<OwnerOrAdminRequirement, CustomerBasket>
{
    // Auth handler is a class responsible for the evaluation of requirements properties
    // A resource-based handler is an auth handler that specifies both a requirement AND 
    // resource type (customer basket)
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, 
        OwnerOrAdminRequirement requirement, 
        CustomerBasket resource)
    {
        // Get current user and check validity
        var currentUserId = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if(string.IsNullOrEmpty(currentUserId))
        {
            // The requirement isn't marked as completed,
            // so we expect returning task here will result in fail
            return Task.CompletedTask;
        }

        // Check that the users Id matches the shopping basket or is admin 
        // If so, pass the requirement, then return a completed task 
        if(Guid.Parse(currentUserId) == resource.Id || context.User.IsInRole(Roles.Admin))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// Marker interface to represent requirement
public class OwnerOrAdminRequirement : IAuthorizationRequirement
{
    
}