using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using WavePoApiSln.Data;
using WavePoApiSln.Models.SensoSection;
using WavePoApiSln.Models.User;

namespace WavePoApiSln.Context
{
    public class JwtContext : DbContext
    {
        public JwtContext(DbContextOptions<JwtContext> options) : base(options) { }
        public DbSet<RoleMaster> RoleMaster { get; set; }
        public DbSet<Department> DepartmentMaster { get; set; }
        public DbSet<IdProofType> IdProofTypes { get; set; }
        public DbSet<CategoryName> Categories { get; set; }
        public DbSet<GeoFence> GeoFenceArea { get; set; }
        public DbSet<VisitorPurpose> VisitorPurpose { get; set; }
        public DbSet<VisitorMaster> VisitorMaster { get; set; }
        public DbSet<VisitorsStatus> VisitorStatus { get; set; }
        public DbSet<AssetType> AssetTypes { get; set; }
        public DbSet<AssetSubType> AssetSubTypes { get; set; }
        public DbSet<DeviceMaster> Device_Master { get; set; }
        public DbSet<VehicleGeoFenceAssignment> VehicleGeoFenceAssignment { get; set; }
        public DbSet<CurrentGpsData> CURRENT_GPS_DATA { get; set; }
        public DbSet<GpsData> GPS_DATA { get; set; }
        public DbSet<InOutGeoFenceData> InOutGeoFenceData { get; set; }
        public DbSet<donation_type> donation_type { get; set; }
        public DbSet<customer_payment> customer_payment { get; set; }
        public DbSet<payment_category> payment_category { get; set; }
        public DbSet<customer_payment_history> customer_payment_history { get; set; }
        public DbSet<EmployeeMaster> EmployeeMaster { get; set; }
        public DbSet<Backend_Master> Backend_Master { get; set; }
        public DbSet<State_Master> State_Master { get; set; }
        public DbSet<Manager_Master> Manager_Master { get; set; }
        public DbSet<RTO_Master> RTO_Master { get; set; }
        public DbSet<district_master> district_master { get; set; }
        public DbSet<product_master> product_master { get; set; }
        public DbSet<manufacturer_product> manufacturer_product { get; set; }
        public DbSet<authority_Master> authority_Master { get; set; }
        public DbSet<vahan_device_master> vahan_device_master { get; set; }
        public DbSet<sim_status_sensorise> sim_status_sensorise { get; set; }
        public DbSet<vahan_activation_request> vahan_activation_request { get; set; }
        public DbSet<vahan_registration_type_master> vahan_registration_type_master { get; set; }
        public DbSet<vahan_device_upload> vahan_device_upload { get; set; }
        public DbSet<sim_integrator_master> sim_integrator_master { get; set; }
        public DbSet<vahan_sim_master> vahan_sim_master { get; set; }
        public DbSet<vahan_order_header_master> vahan_order_header_master { get; set; }
        public DbSet<vahan_order_line_master> vahan_order_line_master { get; set; }
        public DbSet<vahan_activation_request_status> vahan_activation_request_status { get; set; }
        public DbSet<vahan_ar_certificate> vahan_ar_certificate { get; set; }
        public DbSet<vahan_oem_fitment_certificate_details> vahan_oem_fitment_certificate_details { get; set; }
        public DbSet<authority_plan_Master> authority_plan_Master { get; set; }
        public DbSet<store_device_category> store_device_category { get; set; }
        public DbSet<store_device_subcategory> store_device_subcategory { get; set; }
        public DbSet<service_master> service_master { get; set; }
        public DbSet<complaint_master> complaint_master { get; set; }
        public DbSet<user_otp> user_otp { get; set; }
        public DbSet<user_wallets> user_wallets { get; set; }
        public DbSet<user_wallet_transactions> user_wallet_transactions { get; set; }
        public DbSet<PaymentGatewayInfos> PaymentGatewayInfos { get; set; }
        public DbSet<request_status> request_status { get; set; }
        public DbSet<user_request> user_request { get; set; }
        public DbSet<Master_GST> Master_GST { get; set; }
        public DbSet<Shipping_Address> Shipping_Address { get; set; }
        public DbSet<customer_invoices> customer_invoices { get; set; }
        public DbSet<customer_invoices_details> customer_invoices_details { get; set; }
        public DbSet<customer_invoices_products> customer_invoices_products { get; set; }
        public DbSet<master_payment_mode> master_payment_mode { get; set; }
        public DbSet<master_payment_status> master_payment_status { get; set; }
        public DbSet<PaymentDetails> PaymentDetails { get; set; }
        public DbSet<user_request_transaction> user_request_transaction { get; set; }
        public DbSet<master_support_group> master_support_group { get; set; }
        public DbSet<member_group_map> member_group_map { get; set; }
        public DbSet<device_raw_data> device_raw_data { get; set; }
        public DbSet<user_device_request> user_device_request { get; set; }
        public DbSet<user_device_sub_request> user_device_sub_request { get; set; }
        public DbSet<user_service_transaction> user_service_transaction { get; set; }
        public DbSet<user_complaint> user_complaint { get; set; }
        public DbSet<user_complaint_log> user_complaint_log { get; set; }
        public DbSet<master_complaint_priority> master_complaint_priority { get; set; }
        public DbSet<master_refrence_type> master_refrence_type { get; set; }
        public DbSet<master_plan_category> master_plan_category { get; set; }
        public DbSet<maste_plan_sub_category> maste_plan_sub_category { get; set; }
        public DbSet<customer_plan_master> customer_plan_master { get; set; }
        public DbSet<customer_otp> customer_otp { get; set; }
        public DbSet<view_vahan_device_data> view_vahan_device_data { get; set; }
        public DbSet<SocketLog> SocketLog { get; set; }
        public DbSet<customer_otp_wave> customer_otp_wave { get; set; }
        // for taisys api integration       
        public DbSet<sim_activation_master> sim_activation_master { get; set; }
        public DbSet<esim_customer_request_upload> esim_customer_request_upload { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<menu_master> menu_master { get; set; }
        public DbSet<sub_menu_master> sub_menu_master { get; set; }
        public DbSet<master_device_make> master_device_make { get; set; }
        public DbSet<master_device_make_model> master_device_make_model { get; set; }
        public DbSet<employee_razor_log> employee_razor_log { get; set; }
        public DbSet<senso_access_key_token_master> senso_access_key_token_master { get; set; }
        public DbSet<senso_access_key_token_master_log> senso_access_key_token_master_log { get; set; }
        public DbSet<sim_api_log> sim_api_log { get; set; }

        public DbSet<senso_request_parent> senso_request_parent { get; set; }
        public DbSet<senso_request_child_ccoEntity> senso_request_child_ccoEntity { get; set; }
        public DbSet<senso_request_child_mkycEntity> senso_request_child_mkycEntity { get; set; }
        public DbSet<vahan_taisys_default_ip_mobile> vahan_taisys_default_ip_mobile { get; set; }
        public DbSet<vahan_device_master_log> vahan_device_master_log { get; set; }
        public DbSet<vahan_device_master_delete_log> vahan_device_master_delete_log { get; set; }
        public DbSet<vahan_sim_profile> vahan_sim_profile { get; set; }
        public DbSet<taisys_bulk_request_master> taisys_bulk_request_master { get; set; }
        public DbSet<taisys_bulk_request_child> taisys_bulk_request_child { get; set; }



        public DbSet<taisys_activation_request_parent> taisys_activation_request_parent { get; set; }

        public DbSet<taisys_activation_request_child> taisys_activation_request_child { get; set; }

        public DbSet<VahanMenuMaster> VahanMenuMaster { get; set; }
        public DbSet<role_menu_access_master> role_menu_access_master { get; set; }

        public DbSet<role_menu_user_access_master> role_menu_user_access_master { get; set; }
        public DbSet<vahan_cust_device_master> vahan_cust_device_master { get; set; }

        public DbSet<vahan_customer_payment> vahan_customer_payment { get; set; }

        public DbSet<EmployeeHierarchyVM> EmployeeHierarchy { get; set; }


        public DbSet<master_sim_profile> master_sim_profile { get; set; }

        public DbSet<vahan_role_menu_maping> vahan_role_menu_maping { get; set; }

        public DbSet<master_branch> master_branch { get; set; }

        public DbSet<customer_plan_master_default> customer_plan_master_default { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InOutGeoFenceData>().HasNoKey();
            modelBuilder.Entity<VehicleGeoFenceAssignment>().HasNoKey();
            //modelBuilder.Entity<VehicleGeoFenceAssignment>().HasNoKey();
            modelBuilder.Entity<vahan_device_master>().ToTable(tb => tb.HasTrigger("trigger_vahan_device_master"));
            modelBuilder.Entity<user_wallets>().ToTable(tb => tb.HasTrigger("trg_update_wallet"));
            modelBuilder.Entity<user_wallet_transactions>().ToTable(tb => tb.HasTrigger("trg_wallet_update_on_reject"));
            modelBuilder.Entity<esim_customer_request_upload>().ToTable(tb => tb.HasTrigger("trg_esim_request_status_update"));
            modelBuilder.Entity<EmployeeHierarchyVM>().HasNoKey();
        }



    }
}
