using shoes.AppForms;
using shoes.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace shoes.AppServices
{
    /// <summary>
    /// PKGH
    /// Помнит текущего пользователя
    /// и некоторые формы.
    /// </summary>
    internal class ContextManager
    {
        public static User user;
        public static ParentForm parentForm;        
        public static ProductForm productForm;
        public static LoginForm loginForm;
        public static OrderForm orderForm;
    }
}
