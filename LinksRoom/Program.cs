using LinksRoom.CustomTokenProviders;
using LinksRoom.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using LinksRoom.Services;
using Microsoft.AspNetCore.SpaServices.ReactDevelopmentServer;
using Microsoft.AspNetCore.StaticFiles;
using Amazon.S3;
using Amazon.Runtime;
using LinksRoom.Interfaces;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LinksRoomContext>(option => option.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ));
builder.Services.AddIdentity<User, IdentityRole>(opt =>
{
    opt.Password.RequiredLength = 7;
    opt.Password.RequireDigit = false;
    opt.Password.RequireUppercase = false;
    opt.User.RequireUniqueEmail = true;
    opt.SignIn.RequireConfirmedEmail = true;
    opt.Tokens.EmailConfirmationTokenProvider = "emailconfirmation";
})
 .AddEntityFrameworkStores<LinksRoomContext>()
 .AddDefaultTokenProviders()
 .AddTokenProvider<EmailConfirmationTokenProvider<User>>("emailconfirmation")
 .AddErrorDescriber<IdentityErrorDescriber>();
builder.Services.Configure<DataProtectionTokenProviderOptions>(opt =>
    opt.TokenLifespan = TimeSpan.FromHours(2));
builder.Services.Configure<EmailConfirmationTokenProviderOptions>(opt =>
    opt.TokenLifespan = TimeSpan.FromDays(3));


var emailConfig = new EmailConfirmationTokenProviderOptions();
builder.Services.AddSingleton(emailConfig);
builder.Services.AddTransient<IEmailSender, EmailSender>();

//BlobContainerClient blobContainer = new BlobContainerClient(
//    builder.Configuration.GetValue<string>("BlobConnectionString"),
//    builder.Configuration.GetValue<string>("BlobContainerName")
//    );
//builder.Services.AddSingleton(blobContainer);


//builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
//builder.Services.AddAWSService<IAmazonS3>();
//builder.Services.AddScoped<IFileStorage, AWSFileStorage>();
var accessKey = builder.Configuration.GetValue<string>("AccessKey");
var secretKey = builder.Configuration.GetValue<string>("SecretKey");
var credentials = new BasicAWSCredentials(accessKey, secretKey);
var config = new AmazonS3Config()
{
    RegionEndpoint = Amazon.RegionEndpoint.EUNorth1
};
// initialise client
var client = new AmazonS3Client(credentials, config);

builder.Services.AddSingleton<AmazonS3Client>(client);
//builder.Services.AddSingleton<IFileStorage, AWSFileStorage>();

builder.Services.AddSingleton<IFileStorage, ServerStorage>();



builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
);
builder.Services.AddSpaStaticFiles(configuration =>
{
    configuration.RootPath = "react-app/build";
});

var app = builder.Build();
IWebHostEnvironment env = app.Services.GetRequiredService<IWebHostEnvironment>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
if (env.IsDevelopment())                  
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".gltf"] = "model/gltf+json";
app.UseSpaStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSpaStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller}/{action=Index}/{id?}");
});
app.UseSpa(spa =>
    {
        spa.Options.SourcePath = "react-app";
        if (env.IsDevelopment())
        {
            spa.UseReactDevelopmentServer(npmScript: "start");
        }
    });


app.Run();