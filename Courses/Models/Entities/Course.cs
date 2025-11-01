using Courses.Models.ValueTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Courses.Models.Entities;

public partial class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titolo obbligatorio")]
    [RegularExpression(@"\S+",ErrorMessage ="Inserire il Titolo")]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    [Required(ErrorMessage = "Campo Autore Obbligatorio")]
    [RegularExpression(@"\S+", ErrorMessage = "Inserire l'autore")]
    public string Author { get; set; } = null!;

    public string? Email { get; set; }

    public double Rating { get; set; }

    
    public Money FullPrice { get; private set; }

    //[Required(ErrorMessage = "Campo Autore Obbligatorio")]
    //[RegularExpression(@"\S+", ErrorMessage = "Inserire l'autore")]
    //public string FullPriceCurrency { get; set; } = null!;

    public Money CurrentPrice { get; private set; }

    //[Required(ErrorMessage = "Campo Valuta Obbligatorio")]
    //[RegularExpression(@"\S+", ErrorMessage = "Inserire la valuta")]
    //public string CurrentPriceCurrency { get; set; } = null!;

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public void changePrices(Money newFullPrice, Money newCurrentPrice)
    {
        if (newFullPrice == null || newCurrentPrice == null)
        {
            throw new ArgumentException("I prezzi non possono essere null");
        }
        if (newFullPrice.Currency != newCurrentPrice.Currency)
        {
            throw new ArgumentException("Le valuta devono coincidere");
        }
        if (newFullPrice.Amount < newCurrentPrice.Amount)
        {
            throw new ArgumentException("Il prezzo pieno deve essere maggiore di quello scontato");
        }
        FullPrice = newFullPrice;
        CurrentPrice = newCurrentPrice;
    }
}
