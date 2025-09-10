using System.Net;
using Microsoft.VisualBasic;

namespace TDDTest;


public class UnitTest1
{
    private readonly HttpClient _httpClient;

    public UnitTest1(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    [Fact]
    public async void GetAPI_Returns_Success()
    {
        //Arrange
        string api1 = "https://restcountries.com/v3.1/name/deutschland";
        //Act
        var sut = await _httpClient.GetAsync(api1);
        //Assert
        sut.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, sut.StatusCode);
    }

    [Fact]
    public async void Creating_New_Policy_Returns_Success()
    {
        //Arrange
        string api = "/policies";
        Policy newPolicy = new Policy { Name = "Bobs Versicherung", Premium = 1000, Id = 123 };
        //Act
        var sut = await _httpClient.PostAsJsonAsync<Policy>(api, newPolicy);
        //Assert
        Assert.Equal(HttpStatusCode.Created, sut.StatusCode);

        var newlyCreatedPolicy = await sut.Content.ReadFromJsonAsync<Policy>();
        Assert.Equal(newPolicy.Name, newlyCreatedPolicy!.Name);
    }

    [Fact]
    public async void Updating_New_Policy_Returns_Success()
    {
        //Arrange
        string api = "/policies";
        Policy newPolicy = new Policy { Name = "Bobs Versicherung", Premium = 1000, Id = 123 };
        //Act
        var sut = await _httpClient.PutAsJsonAsync<Policy>(api, newPolicy);
        //Assert
        Assert.Equal(HttpStatusCode.Created, sut.StatusCode);

        var newlyCreatedPolicy = await sut.Content.ReadFromJsonAsync<Policy>();
        Assert.Equal(newPolicy.Name, newlyCreatedPolicy!.Name);
    }

    [Fact]
    public async void Deleting_Policy_Returns_Success()
    {
        //Arrange
        string url = "/policies/123";
        //Act
        var sut = await _httpClient.DeleteAsync(url);
        //Assert
        sut.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NoContent, sut.StatusCode);
    }

    

    [Fact]
    public async void Getting_Policy_By_Id_Returns_Success()
    {
        //Arrange
        string url = "/policies/1";
        //Act
        var sut = await _httpClient.GetAsync(url);
        //Assert
        Assert.Equal(HttpStatusCode.OK, sut.StatusCode);

        var receivedPolicy = sut.Content.ReadFromJsonAsync<Policy>();
        Assert.Equal(1, receivedPolicy.Id);

    }

    public class Policy
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Premium { get; set; }
    }
}