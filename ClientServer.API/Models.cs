using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClientServer.API;

public sealed class Server
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ID { get; set; }
    [Required]
    public string IP { get; set; }
    [Required]
    [Range(minimum: 1000, maximum: 9999)]
    public int Port { get; set; }
    public string Alias { get; set; }
    public List<Client> Clients { get; } = new();
}

public sealed class Client
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ID { get; set; }
    [Required]
    public long ServerID { get; set; }
    public Server Server { get; set; }
    public string Key { get; set; }
    public string Alias { get; set; }
}