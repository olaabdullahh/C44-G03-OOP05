using assignment.Authentication;
using assignment.Notification;
using assignment.Shape;


namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //  Define an interface named IShape with a property Area and a method DisplayShapeInfo. Create two interfaces, ICircle and IRectangle,
            //  that inherit from IShape. Implement these interfaces in classes Circle and Rectangle.
            //  Test your implementation by creating instances of both classes and displaying their shape information.

            //Circle circle = new Circle() { Radius = 7};
            //     circle.DisplayShapeInfo();
            //   Rectangle rectangle = new Rectangle() { Width = 10, Height = 20};
            //     rectangle.DisplayShapeInfo();


            #endregion



            #region Q2
            /*
             In this example, 
            1-We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser
            . The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
            2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password with the stored credentials
            . It returns true if the user is authenticated and false otherwise. The AuthorizeUser method checks if the user with the given username has the specified role
            . It returns true if the user is authorized and false otherwise.
            3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService.
            We then call the AuthenticateUser and AuthorizeUser methods using this interface reference..
             */
            //IAuthenticationService authenticationService = new BasicAuthenticationService();
            //bool isUser = authenticationService.AuthenticateUser("ola", "123");

            //Console.WriteLine(isUser);

            //bool isAdmin = authenticationService.AuthorizeUser("ola", "admin");

            //Console.WriteLine(isAdmin);


            // isUser = authenticationService.AuthenticateUser("mohamed", "456");

            //Console.WriteLine(isUser);
            //isAdmin = authenticationService.AuthorizeUser("mohamed", "user");
            //Console.WriteLine(isAdmin);



            #endregion



            #region Q3
            /* we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
             */

            INotificationService EmailNotification = new EmailNotificationService() ;
            EmailNotification.SendNotification("Ola", "Please Answer The message");
            Console.WriteLine("================");
            INotificationService SmsNotification = new SmsNotificationService() ;
            SmsNotification.SendNotification("ola", "Please Answer The message");
            Console.WriteLine("================");
            INotificationService PushNotification = new PushNotificationService() ;
            PushNotification.SendNotification("ola", "Please Answer The message");

            #endregion
        }
    }
}
