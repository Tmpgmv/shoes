using System;
using System.IO;
using System.Windows.Forms;


namespace shoes.AppServices
{
    internal class FileManager
    {
        public static string getImgPath(string fileName)
        {
            return System.IO.Path.Combine(Application.StartupPath, "img", fileName);
        }

        internal static void DeleteFile(string photo)
        {                        

            if (photo.Trim().Equals(""))
            {
                return;
            }

            try
            {
                File.Delete(getImgPath(photo));
            }
            catch (Exception e)
            {
                int a = 0;  // PKGH Строка не задействована в реализации бизнес-логики. Для целей отладки.
                // PKGH Ничего не делаем.
            }
        }
    }
}
