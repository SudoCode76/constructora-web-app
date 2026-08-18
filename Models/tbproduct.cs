namespace constructora.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class tbproduct
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public tbproduct()
        {
            this.tbsalesdetails = new HashSet<tbsalesdetail>();
            this.status = true;
            this.createdAt = DateTime.Now;
        }

        public int PK_product { get; set; }

        [Display(Name = "Unidad de Medida")]
        public Nullable<int> FK_unitMeasure { get; set; }

        [Required(ErrorMessage = "El proveedor es obligatorio.")]
        [Display(Name = "Proveedor")]
        public int FK_supplier { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [Display(Name = "Marca")]
        public int FK_brand { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Display(Name = "Categoría")]
        public int FK_category { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre del producto no puede tener más de 100 caracteres.")]
        [Display(Name = "Nombre del Producto")]
        public string productName { get; set; }

        [Required(ErrorMessage = "La imagen es obligatoria.")]

        [Display(Name = "Imagen")]
        public string image { get; set; }

        [StringLength(255, ErrorMessage = "La descripción no puede tener más de 255 caracteres.")]
        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string description { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo.")]
        [Display(Name = "Precio")]
        public decimal price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio de oferta debe ser un valor positivo.")]
        [Display(Name = "Precio de Oferta")]
        public Nullable<decimal> priceOffer { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser un valor positivo.")]
        [Display(Name = "Stock")]
        public int stock { get; set; }

        public bool status { get; set; }
        public Nullable<System.DateTime> createdAt { get; set; }
        public Nullable<System.DateTime> updatedAt { get; set; }

        public virtual tbbrand tbbrand { get; set; }
        public virtual tbcategory tbcategory { get; set; }
        public virtual tbsupplier tbsupplier { get; set; }
        public virtual tbunitsofmeasure tbunitsofmeasure { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<tbsalesdetail> tbsalesdetails { get; set; }
    }
}
