using shoes.AppConstants;
using shoes.AppForms;
using shoes.AppModels;
using shoes.AppServices;
using Shoes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shoes.AppControls
{
    public partial class ProductUserControl : UserControl
    {
        Product _product;
        public ProductUserControl(Product product)
        {
            InitializeComponent();
            _product = product;
            ShowProductInfo();
            HighlightGreatDiscount();
            HighlightAbsent();
            HideDeleteButton();
        }

        private void HideDeleteButton()
        {
            deleteButton.Visible = ContextManager.user.Role == "Администратор";
        }

        private void HighlightAbsent()
        {
            // PKGH На всякий случай предусмотрим и отрицательное количество.
            if (_product.Stock <= 0)
            {
                this.BackColor = System.Drawing.Color.LightBlue;
            }
        }

        private void HighlightGreatDiscount()
        {
            if (_product.Discount > 15)
            {
                this.BackColor = ColorTranslator.FromHtml(AppConstants.Color.greatDiscount);
            }
        }

        private void ShowProductInfo()
        {
            categoryProductName.Text = $"{_product.Category} | {_product.ProductName}";
            description.Text = $"Описание товара: {_product.Description}";
            manufacturer.Text = $"Производитель: {_product.Manufacturer.ManufacturerName}";
            supplier.Text = $"Поставщик: {_product.Supplier.SupplierName}";
            oldPrice.Text = getOldPrice();
            price.Text = getPrice();
            unitOfMeasurement.Text = $"Единица измерения: {_product.UnitOfMeasurement}";
            stock.Text = $"Количество на складе: {_product.Stock}";
            photo.Image = getImage();
            discount.Text = String.Format("{0} %", _product.Discount);
            idLabel.Text = $"Id: {_product.IdProduct}";
        }

        private Image getImage()
        {

            Image img;
            try
            {                
                {                    
                    img = new Bitmap(Image.FromFile(FileManager.getImgPath(_product.Photo)));
                }

            }
            catch (FileNotFoundException ex)
            {
                img = Image.FromFile(FileManager.getImgPath(FilePath.defaultPicture));
            }

            return img;

        }

        private string getOldPrice()
        {
            return _product.Discount > 0 ? $"{_product.Price} руб." : "";
        }

        private string getPrice()
        {
            double tmpPrice = _product.Price;

            if (_product.Discount > 0)
            {
                tmpPrice = _product.Price * ((100 - _product.Discount) / 100);
            }

            return String.Format("Цена: {0} руб.", tmpPrice.ToString("F2", CultureInfo.InvariantCulture));
        }

        private void product_Click(object sender, EventArgs e)
        {
            if (ContextManager.user.Role != "Администратор") 
            {
                return;
            }                 

            CreateUpdateProductForm createUpdateProduct = new CreateUpdateProductForm(_product);
            DialogResult productSaved = createUpdateProduct.ShowDialog();

            if (productSaved == DialogResult.OK)
            {
                ContextManager.productForm.RefreshProductList();                
            }
        }

        private void deleteProductButton_Click(object sender, EventArgs e)
        {
            DialogResult toBeDeleted = MessageBox.Show("Удалить?", "Удалить?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (toBeDeleted == DialogResult.OK)
            {
                try
                {
                    Program.context.Product.Remove(_product);
                    Program.context.SaveChanges();
                    ContextManager.orderForm.RefreshOrderList();
                    FileManager.DeleteFile(_product.Photo);
                }
                catch (DbUpdateException ex)
                {
                    MessageBox.Show("Товар заказан. Его нельзя удалить.", "Товар заказан. Его нельзя удалить.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }
    }
}
