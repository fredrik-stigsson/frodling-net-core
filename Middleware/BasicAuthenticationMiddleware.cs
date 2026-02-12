using System.Text;
using System.Text.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Annytab.Frodling.Services;
using Annytab.Frodling.Models;
using Microsoft.AspNetCore.Mvc;

namespace Annytab.Frodling.Middleware;

public class BasicAuthenticationMiddleware : AuthenticationHandler<AuthenticationSchemeOptions> {
    
    #region Variables

    private readonly AdministratorService AdministratorService;

    #endregion

    #region Constructors

    // Creates an instance
    public BasicAuthenticationMiddleware(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
        UrlEncoder encoder, AdministratorService administratorService)
        : base(options, logger, encoder) {

        this.AdministratorService = administratorService;

    } // End of the constructor

    #endregion

    #region Methods

    // Handle autentication
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync() {
        
        // Make sure that there is an Authorization header
        if (Request.Headers.ContainsKey("Authorization") == false) {
            return await Task.FromResult(AuthenticateResult.Fail("No Authorization header"));
        }

        // Get the authorization header
        string authHeader = Request.Headers["Authorization"].ToString();

        // Get email and password from token
        string authToken = authHeader.Substring("Basic ".Length).Trim();
        string decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(authToken));
        Int32 seperatorIndex = decodedToken.IndexOf(":");
        string email = decodedToken.Substring(0, seperatorIndex);
        string password = decodedToken.Substring(seperatorIndex + 1);

        // Get an administrator
        AdministratorModel user = await this.AdministratorService.GetOneByEmail(email);

        // Validate the password
        if (user != null && await this.AdministratorService.ValidatePassword(user, password))
        {
            // Create claims
            ClaimsIdentity identity = new ClaimsIdentity(Scheme.Name);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id!));
            identity.AddClaim(new Claim(ClaimTypes.Role, user.Role!));
            identity.AddClaim(new Claim("Administrator", JsonSerializer.Serialize<AdministratorModel>(user)));
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            AuthenticationTicket ticket = new AuthenticationTicket(principal, Scheme.Name);

            // Return success
            return await Task.FromResult(AuthenticateResult.Success(ticket));
        }
        else {

            // Return failure
            return await Task.FromResult(AuthenticateResult.Fail("Incorrect username or password"));
        }

    } // End of the HandleAuthenticateAsync method

    #endregion

} // End of the class