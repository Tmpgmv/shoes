using Microsoft.VisualStudio.TestTools.UnitTesting;
using shoes.AppModels;
using shoes.AppServices;
using Shoes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace shoes.AppForms
{
    public partial class CreateUpdateProductForm : ParentForm
    {
        private Product _product;
        
        public CreateUpdateProductForm()
        {
            InitializeComponent();
            _product = new Product();
            Program.context.Product.Add(_product);
        }

        public CreateUpdateProductForm(Product product)
        {
            InitializeComponent();
            _product = product;
        }


        private void CreateUpdateProduct_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "grablevskiy_shoes1DataSet.Manufacturer". При необходимости она может быть перемещена или удалена.
            this.manufacturerTableAdapter.Fill(this.grablevskiy_shoes1DataSet.Manufacturer);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "grablevskiy_shoes1DataSet.Supplier". При необходимости она может быть перемещена или удалена.
            this.supplierTableAdapter.Fill(this.grablevskiy_shoes1DataSet.Supplier);
            FillForm();
        }

        private void FillForm()
        {
            skuTextBox.Text = _product.Sku;
            productNameComboBox.Text = _product.ProductName;
            unitOfMeasurementComboBox.Text = _product.UnitOfMeasurement;
            priceTextBox.Text = _product.Price.ToString("F2", CultureInfo.InvariantCulture);
            supplierIdComboBox.SelectedValue = _product.SupplierId;
            manufacturerIdComboBox.SelectedValue = _product.ManufacturerId;
            categoryComboBox.Text = _product.Category;
            discountNumericUpDown.Value = (decimal)_product.Discount;
            stockNumericUpDown.Value = _product.Stock;
            descriptionTextBox.Text = _product.Description;
            photoTextBox.Text = _product.Photo;
        }

        private void CreateUpdateProduct_Shown(object sender, EventArgs e)
        {
            FormManager.PrepareForm("Добавить/редактировать товар", false);
        }

        private void saveProductButton_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Иправьте ошибки в форме перед сохранением.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {                
                string newFileName = saveImage();
                photoTextBox.Text = newFileName;
                DeleteOldPhoto();
                FillModelFields();
                Program.context.SaveChanges();
                MessageBox.Show("Данные сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// PKGH
        /// Старый файл удаляем.
        /// Ситуация возможна в случае изменения товара.
        /// </summary>
        private void DeleteOldPhoto()
        {
            if (!(_product.Photo is null))
            {
                FileManager.DeleteFile(_product.Photo); 
            }
        }

        private string saveImage()
{
    // PKGH Файл не выбирали, но нажали кнопку "Сохранить".
    if (string.IsNullOrEmpty(openFileDialog1.FileName) || openFileDialog1.FileName == "openFileDialog1")
    {
        return "";
    }

    Image originalImage = Image.FromFile(openFileDialog1.FileName);

    Dictionary<string, int> newImageSize = getNewImageSize(originalImage);

    // PKGH Создаем изображение не более максимальных размеров.
    Bitmap resizedImage = new Bitmap(originalImage, newImageSize["width"], newImageSize["height"]);

    string fileName = Guid.NewGuid().ToString().Substring(0, 8) + ".jpg"; // PKGH Генерация уникального имени файла. Длина - 8 символов.
    string savePath = FileManager.getImgPath(fileName);

    // Сохраняем изображение
    resizedImage.Save(savePath);

    // Освобождаем ресурсы
    originalImage.Dispose();
    resizedImage.Dispose();

    return fileName;    
}

/// <summary>
/// PKGH
/// Файл будет сохраняться с размером не более 300 х 200.
/// Получить размеры нового файла.
/// </summary>
/// <param name="originalImage"></param>
/// <returns></returns>
/// <exception cref="NotImplementedException"></exception>
private Dictionary<string, int> getNewImageSize(Image originalImage)
{
            int maxWidth = 300;
            int maxHeight = 200;

            float ratioX = (float)maxWidth / originalImage.Width;
            float ratioY = (float)maxHeight / originalImage.Height;
            float ratio = Math.Min(ratioX, ratioY);

            int newWidth = (int)(originalImage.Width * ratio);
            int newHeight = (int)(originalImage.Height * ratio);

            Dictionary<string, int> result = new Dictionary<string, int>();
            result.Add("width", newWidth); 
            result.Add("height", newHeight);

            return result;
}

        private void FillModelFields()
        {
            _product.Sku = skuTextBox.Text;
            _product.ProductName = productNameComboBox.Text;
            _product.UnitOfMeasurement = unitOfMeasurementComboBox.Text;
            float.TryParse(priceTextBox.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float val);
            _product.Price = Math.Round(val, 2);
            _product.SupplierId = (int)supplierIdComboBox.SelectedValue;
            _product.ManufacturerId = (int)manufacturerIdComboBox.SelectedValue;
            _product.Category = categoryComboBox.Text;
            _product.Discount = (float)(discountNumericUpDown.Value);
            _product.Stock = (int)(stockNumericUpDown.Value);
            _product.Description = descriptionTextBox.Text;
            _product.Photo = photoTextBox.Text;
        }

        private void openFileDialogButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg";
            if (openFileDialog1.ShowDialog() == DialogResult.OK) 
            {
                openFileDialog1.OpenFile();
            }                
            photoTextBox.Text = Path.GetFileName(openFileDialog1.FileName);
        }


        private void skuTextBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }

        private void productNameComboBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }

        private void unitOfMeasurementComboBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }
        private void priceTextBox_Validating(object sender, CancelEventArgs e)
        {
            Regex regex = new Regex(@"^\d+(\.\d{1,2})?$");
            CultureInfo culture = CultureInfo.InvariantCulture; // PKGH '.' - десятичный разделитель.
            float val;

            if (string.IsNullOrWhiteSpace(priceTextBox.Text))
            {
                e.Cancel = true; // PKGH Предотвратить потерю фокуса.
                FormManager.ErrorProvider.SetError(priceTextBox, "Введите корректные данные!"); // PKGH показать подсказку.
            }
            else if (!regex.IsMatch(priceTextBox.Text))
            {
                e.Cancel = true; // PKGH Предотвратить потерю фокуса.
                FormManager.ErrorProvider.SetError(priceTextBox, "Допустимо неотрицательное число. Не более двух знаков после запятой. Десятичный разделитель - точка."); // PKGH показать подсказку.
            }
            else if (float.TryParse(priceTextBox.Text, NumberStyles.Float, culture, out val) && val == 0f)
            {
                e.Cancel = true; // PKGH Предотвратить потерю фокуса.
                FormManager.ErrorProvider.SetError(priceTextBox, "Вы бесплатно раздаете?"); // PKGH показать подсказку.                
            }
            else
            {                
                Debug.Assert(val > 0f); // PKGH Применение отладочного класса. 
                FormManager.ErrorProvider.SetError(priceTextBox, null); // PKGH Ошибок нет. Очистить ошибки, если таковые были ранее.               
            }
        }

        private void supplierIdComboBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }

        private void manufacturerIdComboBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }

        private void categoryComboBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e);
        }

        private void descriptionTextBox_Validating(object sender, CancelEventArgs e)
        {
            FormManager.ValidateGeneral(sender, e); 
        }
    }
}
