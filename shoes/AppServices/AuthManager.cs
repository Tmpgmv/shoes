using shoes.AppExceptions;
using shoes.AppForms;
using shoes.AppModels;
using Shoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shoes.AppServices
{
    /// <summary>
    /// PKGH 
    /// Авторизация и аутентификация
    /// </summary>
    internal class AuthManager
    {
        public static void login(string login, string password, LoginForm loginForm)
        {
            User tmpUser = Program.context.User.Where(user => user.Login == login).FirstOrDefault();
            if (tmpUser == null)
            {
                throw new UnauthorizedException();
            }
            else
            {
                ContextManager.user = tmpUser;

                ProductForm productForm = new ProductForm();
                productForm.Show();

                ContextManager.loginForm = loginForm;
                ContextManager.productForm = productForm;

                loginForm.Hide();
            }
        }

        public static void logout(ParentForm form)
        {
            ContextManager.user = null;
            form.Hide();
            ContextManager.loginForm.Show();
        }
    }
}
