using System.ComponentModel.DataAnnotations;

public class MembershipType
{
    public byte Id { get; set; }

    [Required] // This makes the column NOT NULL in the database
    public string Name { get; set; }

    public short SignUpFee { get; set; }
    public byte DurationInMonths { get; set; }
    public byte DiscountRate { get; set; }

    public static readonly byte Unknown = 0;
    public static readonly byte PayAsYouGo = 1;
}