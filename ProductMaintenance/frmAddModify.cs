using ProductMaintenance.Models.Datalayer;
namespace ProductMaintenance;

public partial class frmAddModify : Form
{
    public frmAddModify()
    {
        InitializeComponent();
        this.AcceptButton = btnAccept;
        this.CancelButton = btnCancel;
    }


    // add public property for a Product entity 
    public Product Product { get; set; } = null!;

    public bool IsAdd { get; set; }

    private void frmAddModify_Load(object sender, EventArgs e)
    {
        if (IsAdd)
        {
            Text = "Add Product";
            // initialize form level Product property
            Product = new Product();

        }
        else
        {
            Text = "Modify Product";
            txtProductCode.ReadOnly = true;   // can't change existing product code
            txtProductCode.Text = Product.ProductCode;
            txtDescription.Text = Product.Description;
            txtUnitPrice.Text = Product.UnitPrice.ToString("0.00");
            txtOnHand.Text = Product.OnHandQuantity.ToString();
            DisplayProduct();
        }
    }

    private void DisplayProduct()
    {
        // display the product information
        if (Product == null)
            return;
        txtProductCode.Text = Product.ProductCode;
        txtDescription.Text = Product.Description;
        txtUnitPrice.Text = Product.UnitPrice.ToString("0.00");
        txtOnHand.Text = Product.OnHandQuantity.ToString();

        txtDescription.Focus();
    }
    

    private void btnAccept_Click(object sender, EventArgs e)
    {
        if (IsValidData())
        {
            if (IsAdd)
            {
                Product = new Product();
                txtProductCode.ReadOnly = false;  // allow entry of new product code
                Product.ProductCode = txtProductCode.Text;
                Product.Description = txtDescription.Text;
                Product.UnitPrice = decimal.Parse(txtUnitPrice.Text);
                Product.OnHandQuantity = int.Parse(txtOnHand.Text);
                DisplayProduct();
            }
            LoadProductData();
            DialogResult = DialogResult.OK;
        }
    }

    private bool IsValidData()
    {
        bool success = true;
        string errorMessage = "";

        errorMessage += Validator.IsPresent(txtProductCode.Text, "Product Code");
        errorMessage += Validator.IsPresent(txtDescription.Text, "Description");
        errorMessage += Validator.IsPresent(txtUnitPrice.Text, "Unit Price");
        errorMessage += Validator.IsDecimal(txtUnitPrice.Text, "Unit Price");
        errorMessage += Validator.IsPresent(txtOnHand.Text, "On Hand Quantity");
        errorMessage += Validator.IsInt32(txtOnHand.Text, "On Hand Quantity");

        if (!string.IsNullOrEmpty(errorMessage))
        {
            success = false;
            MessageBox.Show(errorMessage, "Entry Error");
        }
        return success;
    }

    private void LoadProductData()
    {
        // load user entries in Product property 

        if (Product == null) Product = new Product();

        if (IsAdd)
        {
            Product.ProductCode = txtProductCode.Text.Trim();
        }

        Product.Description = txtDescription.Text.Trim();
        Product.UnitPrice = decimal.Parse(txtUnitPrice.Text);
        Product.OnHandQuantity = int.Parse(txtOnHand.Text.Trim());
    }


    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
