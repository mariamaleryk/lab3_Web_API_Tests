using lab3.Models;
using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using System.Net;
using TechTalk.SpecFlow;

namespace lab3.Steps
{
    [Binding]
    public class BookingSteps
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private BookingModel newBooking;
        private static int createdBookingId;
        private static string authToken;

        public BookingSteps()
        {
            client = new RestClient("https://restful-booker.herokuapp.com/");
        }

        [Given(@"I have booking data")]
        public void GivenIHaveBookingData()
        {
            newBooking = new BookingModel
            {
                firstname = "Ivan",
                lastname = "Tester",
                totalprice = 123,
                depositpaid = true,
                bookingdates = new BookingDates { checkin = "2024-01-01", checkout = "2024-01-05" },
                additionalneeds = "Breakfast"
            };
        }

        [When(@"I send a POST request to create a booking")]
        public void WhenISendAPOSTRequestToCreateABooking()
        {
            request = new RestRequest("booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            string jsonBody = JsonConvert.SerializeObject(newBooking);
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            response = client.Execute(request);
        }

        [Then(@"the booking response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(statusCode));
        }

        [Then(@"the response should contain a valid booking ID")]
        public void ThenTheResponseShouldContainAValidBookingID()
        {
            var content = JsonConvert.DeserializeObject<BookingResponse>(response.Content);
            Assert.NotNull(content);
            Assert.That(content.bookingid, Is.GreaterThan(0));

            createdBookingId = content.bookingid;
        }

        [Given(@"I have a valid booking ID")]
        public void GivenIHaveAValidBookingID()
        {
            if (createdBookingId == 0)
            {
                createdBookingId = 1;
            }
        }

        [When(@"I send a GET request to fetch the booking")]
        public void WhenISendAGETRequestToFetchTheBooking()
        {
            request = new RestRequest($"booking/{createdBookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            response = client.Execute(request);
        }

        [Then(@"the received booking data should match the requested ID")]
        public void ThenTheReceivedBookingDataShouldMatchTheRequestedID()
        {
            var content = JsonConvert.DeserializeObject<BookingModel>(response.Content);
            Assert.NotNull(content);
        }

        [Given(@"I am authorized as an admin")]
        public void GivenIAmAuthorizedAsAnAdmin()
        {
            var authClient = new RestClient("https://restful-booker.herokuapp.com/");
            var authRequest = new RestRequest("auth", Method.Post);
            authRequest.AddHeader("Content-Type", "application/json");

            authRequest.AddJsonBody(new { username = "admin", password = "password123" });

            var authResponse = authClient.Execute(authRequest);
            var authData = JsonConvert.DeserializeObject<AuthResponse>(authResponse.Content);
            authToken = authData.token;
        }


        [When(@"I update the booking total price to (.*)")]
        public void WhenIUpdateTheBookingTotalPriceTo(int newPrice)
        {
            request = new RestRequest($"booking/{createdBookingId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            request.AddHeader("Cookie", $"token={authToken}");

            if (newBooking == null)
            {
                newBooking = new BookingModel
                {
                    firstname = "Ivan",
                    lastname = "Tester",
                    totalprice = 100,
                    depositpaid = true,
                    bookingdates = new BookingDates { checkin = "2024-01-01", checkout = "2024-01-05" },
                    additionalneeds = "Breakfast"
                };
            }

            newBooking.totalprice = newPrice;

            string jsonBody = JsonConvert.SerializeObject(newBooking);
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            response = client.Execute(request);
        }

        [When(@"I send a DELETE request")]
        public void WhenISendADELETERequest()
        {
            request = new RestRequest($"booking/{createdBookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={authToken}");
            response = client.Execute(request);
        }
    }
}
