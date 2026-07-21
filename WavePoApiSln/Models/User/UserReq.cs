namespace WavePoApiSln.Models.User
{
    public class UserReq
    {
        public int RoleId { get; set; }
        public int ParentId { get; set; }
        //public int? fk_manufacturer_id { get; set; }
        //public int? fk_distributor_Id { get; set; }
        //public int? fk_delaer_id { get; set; }
        //public int? fk_admin_id { get; set; }

    }

    public class UserFilterReq
    {
        public int RoleId { get; set; }
        public int ParentId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }  // for keyword search

    }


    public class DistributorReq
    {
        public int DistributorId { get; set; }
    }

    public class DealerReq
    {
        public int DistributorId { get; set; }
    }

    public class manufacturerReq
    {
        public int manufacturerId { get; set; }
        public int devicetypeId { get; set; } = 0;






    }


    public class manufacturerWithFilterReq
    {
        public int manufacturerId { get; set; }
        public int devicetypeId { get; set; } = 0;


        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }  // for keyword search

        public int? MaxDevices { get; set; } = 0;

        

    }

	public class manufacturerWithFilterV2Req
	{
		public int manufacturerId { get; set; }
		public int devicetypeId { get; set; } = 0;


		public int PageNumber { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public string SearchTerm { get; set; }  // for keyword search

		public int? MaxDevices { get; set; } = 0;

		public int? delaerId { get; set; }



	}



	public class vahan_upload_device_req
	{
		public int po_request_id { get; set; }
		

	}


	public class update_docket_number_req
	{
		public int po_request_id { get; set; }
		public string docket_no { get; set; }


	}

	public class EmployeeReq
    {
        public int EmployeeId { get; set; }

    }

	public class EmployeeV2Req
	{
		public int parentId { get; set; }
		public int clientId { get; set; }

	}

	public class activationReq
    {
        public int EmployeeId { get; set; }
        public int StatusId { get; set; }

    }

    public class activationWithFilterReq
    {
        public int EmployeeId { get; set; }

        public int? manufacturerId { get; set; } = 0;
        public int? distributerId { get; set; } = 0;
        public int? delaerId { get; set; } = 0;


        public int StatusId { get; set; }
        public string? SearchTerm { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }

    public class DeviceReq
    {
        public int EmployeeId { get; set; }
        public string device_imei { get; set; }
    }



    public class manufacturerWithFilterAllReq
    {
        public int manufacturerId { get; set; }
        public int devicetypeId { get; set; } = 0;


        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }  // for keyword search





    }
}
