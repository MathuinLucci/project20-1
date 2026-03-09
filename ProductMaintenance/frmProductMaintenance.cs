using ProductMaintenance.Models.Datalayer;
namespace ProductMaintenance;

public partial class frmProductMaintenance : Form
{
    public frmProductMaintenance()
    {
        InitializeComponent();
        this.AcceptButton = btnGetProduct;
        this.CancelButton = btnExit;
    }

    // add class variables for the DB context and Product entity
    //MMABooksContext context = null!;
    private MMABooksDataAccess data = new();
    Product selectedObject = new()!;


    public class DataAccessException : Exception
    {
        public DataAccessException() { }

        public DataAccessException(string message)
            : base(message) { }

        public DataAccessException(string message, Exception innerException)
            : base(message, innerException) { }
    }


private void btnGetProduct_Click(object sender, EventArgs e)
    {
        if (IsValidData())
        {
            try
            {
                // use the value the user typed, not an uninitialized Product instance
                string productCode = txtProductCode.Text.Trim();
                var verifiedProduct = data.GetProductByCode(productCode);

                if (verifiedProduct == null)
                {
                    MessageBox.Show("Product Not Found");
                    ClearControls();
                }
                else
                {
                    // assign and display the found product
                    selectedObject = verifiedProduct;
                    DisplayProduct();
                }
            }
            catch (Exception ex)
            {
                this.HandleDataAccessError(ex);
            }
        }
    }

    private bool IsValidData()
    {
        bool success = true;
        string errorMessage = "";

        errorMessage = Validator.IsPresent(txtProductCode.Text, "Product Code");
        if (!string.IsNullOrEmpty(errorMessage))
        {
            success = false;
            MessageBox.Show(errorMessage, "Entry Error");
            txtProductCode.Focus();
        }
        return success;
    }

    public void DisplayProduct()
    {
        // display the product information
        txtProductCode.Text = selectedObject.ProductCode;
        txtDescription.Text = selectedObject.Description;
        txtUnitPrice.Text = selectedObject.UnitPrice.ToString("c");
        txtOnHand.Text = selectedObject.OnHandQuantity.ToString();

        txtProductCode.Focus();
    }

    private void ClearControls()
    {
        txtProductCode.Text = "";
        txtDescription.Text = "";
        txtUnitPrice.Text = "";
        txtOnHand.Text = "";
        txtProductCode.Focus();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        frmAddModify addModifyForm = new()
        {
            IsAdd = true,
        };
        DialogResult result = addModifyForm.ShowDialog();

        if (result == DialogResult.OK)
        {
            try
            {
                // get new product, add to database, display product
                selectedObject = addModifyForm.Product;
                data.AddProduct(selectedObject);
                data.UpdateProduct(selectedObject);
                DisplayProduct();
            }
            catch (Exception ex)
            {
                HandleDataAccessError(ex);
            }
        }
    }

    private void btnModify_Click(object sender, EventArgs e)
    {
        frmAddModify addModifyForm = new()
        {
            IsAdd = false,
            // assign class variable to Product property
            Product = selectedObject
        };

        DialogResult result = addModifyForm.ShowDialog();

        if (result == DialogResult.OK)
        {
            try
            {
                // get modified product, update database, display product
                selectedObject = addModifyForm.Product;
                data.UpdateProduct(selectedObject);
                DisplayProduct();
            }
            catch (Exception ex)
            {
                HandleDataAccessError(ex);
            }
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var desc = ""; // get description from class variable
        DialogResult result =
            MessageBox.Show($"Delete {desc}?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            try
            {
                // delete product from database, clear controls
                data.DeleteProduct(selectedObject);
                ClearControls();
            }
            catch (Exception ex)
            {
                HandleDataAccessError(ex);
            }
        }
    }

    private void HandleDataAccessError(Exception ex)
    {
        // surface errors instead of swallowing them so the user can see what's wrong
        var message = ex.Message;
        if (ex.InnerException != null) message += "\n" + ex.InnerException.Message;
        MessageBox.Show(message, ex.GetType().Name);
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
