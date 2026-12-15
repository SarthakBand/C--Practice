namespace Day03_02DemoMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Create helper object known as builder below which will help us set up rest of the project flow
            var builder = WebApplication.CreateBuilder(args);

            //Below line plan to creates a global object of DefaultControllerFactory and RazorViewEngine
            //DefaultControllerFactory finds controller class and 
            //creates object and returns object
            //RazorViewEngine find view i.e. CSHTML page, processes it and returns
            //UI
            builder.Services.AddControllersWithViews();

            //Below line instead of above line, will only plan to create
            //DefaultControllerFactory which is generally used in case Web APIs 
            // where we plan to return only JSON to client. for example react
            //builder.Services.AddControllers();


            //builder.Build(); actually creates those global objects like
            //DefaultControllerFactory or RazorViewEngine
            var app = builder.Build();
            //consider or compare app objects received with
            //var app=express() in node
            //using this app object we will configure the pipeline OR
            //middleware function calls!  

            // Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //}
            //app.UseStaticFiles();

            //Below line configures / creates a route collection globally 
            app.UseRouting();

            //app.UseAuthorization();

            //Add default route to routes collection
            //default is considered as keyword
            //app.MapControllerRoute(
            //   name: "pattern1",
            //   pattern: "{controller=Home}/{action=Index}/{id?}/{name?}/{age?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            //Compare app.Run with app.Listen() - which will reserve a port and
            //starts listening for incoming requests
            app.Run();


            //Now, we have in memory :
            //DefaultControllerFactory object
            //RazorViewEngine object
            //RouteCollection with default pattern /Controller/ActionMethod/ID

            //imagine when a call if given to the server which is started listening
            //at some port number .. then a middleware function like below already
            //exists and gets called..

            //app.Use((request, response, next) => {
            //this middleware already has some logic like:

            //request.path contains "Home/Index"
            //This URL is matched with pattern in route collection
            //which will tell this code
            //Home is Controller Class
            //Index is Method to be called

            //request.path contains "Home/Index" is split by "/"
            //and we get ["Home","Index"]
            //[0] is controller Name
            //i.e. "Home" - is appended with "Controller" word
            //Full name becomes "HomeController"

            //Now, DefaultControllerFactoryObject 's method
            //CreateCotroller("HomeController") is called
            //This method creates HomeController object using 
            //Reflection!! .. refer to Maths Objects creation
            //code using reflection in 01DemoReflection project




            //});

        }
    }

    //public class DefaultControllerFactory { } //this class is already written
    //public class RazorViewEngine { }//this class is already written
}
