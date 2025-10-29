using AutoMapper;
using ResourceManagement.Business_logic_layer.Interfaces;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResourceManagement.Business_logic_layer.Services
{
    public class PayRollService:IPayRollService
    {
        private readonly IPayRollRepository _payrollRepository;
        

        public PayRollService(IPayRollRepository payrollRepository)
        {
            _payrollRepository = payrollRepository;
            
        }

        public async Task<IEnumerable<Payroll>> GetAllPayRollAsync()
        {
            var data = await _payrollRepository.GetAllPayRollAsync();
            return data;
        }

        public async Task<Payroll?> GetPayRollByIdAsync(string payrollId)
        {
            var entity = await _payrollRepository.GetPayRollByIdAsync(payrollId);
            return entity == null ? null :entity;
        }

        public async Task<IEnumerable<Payroll>> GetPayRollByEmployeeIdAsync(string employeeId)
        {
            var data = await _payrollRepository.GetPayRollByEmployeeIdAsync(employeeId);
            return data;
        }

        public async Task<Payroll> CreatePayRollAsync(Payroll dto)
        {
            

            await _payrollRepository.CreatePayRollAsync(dto);


            return dto;
        }

        public async Task<Payroll> UpdatePayRollAsync( Payroll dto)
        {
            var existing = await _payrollRepository.GetPayRollByIdAsync(dto.PayrollId);
            if (existing == null) return null;

            
            await _payrollRepository.UpdatePayRollAsync(dto);


            return dto;
        }

        public async Task<Payroll> DeletePayRollAsync(string payrollId)
        {
            var payroll=await _payrollRepository.DeletePayRollAsync(payrollId);
           
            return payroll ;
        }



    }
}
