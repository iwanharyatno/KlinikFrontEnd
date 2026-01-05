using KlinikFrontEnd.API.Endpoints;
using KlinikFrontEnd.Properties;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd.API
{
    internal class KlinikAPI
    {
        private static HttpClient getClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(Settings.Default.API_BASE_URL)
            };
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GlobalVariables.CurrentUserToken);

            return client;
        }
        private static RefitSettings getSettings()
        {
            var client = new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer()
            };

            return client;
        }

        public static IAuthenticate AuthEndpoint
        { 
            get
            {
                return RestService.For<IAuthenticate>(getClient());
            }
        }

        public static IMedicalRecord MedicalRecordEndpoint
        {
            get
            {
                return RestService.For<IMedicalRecord>(getClient(), getSettings());
            }
        }

        public static IPatient PatientEndpoint
        {
            get
            {
                return RestService.For<IPatient>(getClient(), getSettings());
            }
        }

        public static IMedicine MedicineEndpoint
        {
            get
            {
                return RestService.For<IMedicine>(getClient(), getSettings());
            }
        }

        public static IPrescription PrescriptionEndpoint
        {
            get
            {
                return RestService.For<IPrescription>(getClient(), getSettings());
            }
        }

        public static IRegion RegionEndpoint
        {
            get
            {
                return RestService.For<IRegion>(getClient(), getSettings());
            }
        }

        public static IMedicineType MedicineTypeEndpoint
        {
            get
            {
                return RestService.For<IMedicineType>(getClient(), getSettings());
            }
        }

        public static IMedicineUnit MedicineUnitEndpoint
        {
            get
            {
                return RestService.For<IMedicineUnit>(getClient(), getSettings());
            }
        }

        public static IMedicalLetter MedicalLetterEndpoint
        {
            get
            {
                return RestService.For<IMedicalLetter>(getClient(), getSettings());
            }
        }

        public static IDiagnoses DiagnoseEndpoint
        {
            get
            {
                return RestService.For<IDiagnoses>(getClient(), getSettings());
            }
        }
    }
}
