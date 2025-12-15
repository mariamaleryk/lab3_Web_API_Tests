using lab3.Models;
using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace lab3.Steps
{
    [Binding]
    public class EchoesSteps
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        private EchoesListResponse listResponse;
        private EchoesQuote singleResponse;

        public EchoesSteps()
        {
            client = new RestClient("https://echoes.soferity.com/api/quotes");
        }

        [Given(@"I am ready to use Echoes API")]
        public void GivenIAmReadyToUseEchoesAPI()
        {
            listResponse = null;
            singleResponse = null;
        }


        [When(@"I request all quotes with page (.*) and perPage (.*)")]
        public void WhenIRequestAllQuotesWithPageAndPerPage(int page, int perPage)
        {
            request = new RestRequest("", Method.Get);
            request.AddQueryParameter("page", page);
            request.AddQueryParameter("perPage", perPage);

            response = client.Execute(request);

            if (response.IsSuccessful)
            {
                listResponse = JsonConvert.DeserializeObject<EchoesListResponse>(response.Content);
            }
        }

        [Then(@"I should receive exactly (.*) quotes in the list")]
        public void ThenIShouldReceiveExactlyQuotesInTheList(int count)
        {
            Assert.NotNull(listResponse, "List response is null");
            Assert.That(listResponse.data.Count, Is.EqualTo(count));
        }

        [Then(@"the current page should be (.*)")]
        public void ThenTheCurrentPageShouldBe(int page)
        {
            Assert.That(listResponse.pagination.page, Is.EqualTo(page));
        }

        [When(@"I request the Echoes quote with ID (.*)")]
        public void WhenIRequestTheEchoesQuoteWithID(int id)
        {
            request = new RestRequest($"{id}", Method.Get);
            response = client.Execute(request);

            singleResponse = JsonConvert.DeserializeObject<EchoesQuote>(response.Content);
        }


        [When(@"I request a random Echoes quote")]
        public void WhenIRequestARandomEchoesQuote()
        {
            request = new RestRequest("random", Method.Get);
            response = client.Execute(request);
            singleResponse = JsonConvert.DeserializeObject<EchoesQuote>(response.Content);
        }

        [When(@"I request a random quote by author ""(.*)""")]
        public void WhenIRequestARandomQuoteByAuthor(string author)
        {
            request = new RestRequest("random", Method.Get);
            request.AddQueryParameter("author", author);

            response = client.Execute(request);
            singleResponse = JsonConvert.DeserializeObject<EchoesQuote>(response.Content);
        }


        [Then(@"the Echoes response status code should be (.*)")]
        public void ThenTheEchoesResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode), $"Error content: {response.Content}");
        }

        [Then(@"the Echoes quote author should be ""(.*)""")]
        public void ThenTheEchoesQuoteAuthorShouldBe(string expectedAuthor)
        {
            Assert.NotNull(singleResponse);
            Assert.That(singleResponse.author, Is.EqualTo(expectedAuthor));
        }

        [Then(@"the Echoes quote author should contain ""(.*)""")]
        public void ThenTheEchoesQuoteAuthorShouldContain(string partialAuthor)
        {
            Assert.NotNull(singleResponse);
            Assert.That(singleResponse.author, Does.Contain(partialAuthor).IgnoreCase);
        }

        [Then(@"the Echoes quote should have an ID")]
        public void ThenTheEchoesQuoteShouldHaveAnID()
        {
            Assert.NotNull(singleResponse);
            Assert.That(singleResponse.id, Is.GreaterThan(0));
        }
    }
}