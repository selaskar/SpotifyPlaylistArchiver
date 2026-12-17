using System.ComponentModel.DataAnnotations;
using OnlineProfileArchiver.Common.Resources;

namespace OnlineProfileArchiver.Common.Enums.Errors;

public enum AuthenticationErrors
{
    // Note that we don't need a default, generic item; since we don't throw enum exceptions then. 

    [Display(Name = nameof(ModelStrings.AuthenticationErrors_InteractiveAuthenticationFailed), ResourceType = typeof(ModelStrings))]
    InteractiveAuthenticationFailed = 1,
    [Display(Name = nameof(ModelStrings.AuthenticationErrors_SilentAuthenticationFailed), ResourceType = typeof(ModelStrings))]
    SilentAuthenticationFailed = 2,
}