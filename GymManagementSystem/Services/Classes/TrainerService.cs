using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        public TrainerService(ITrainerRepository trainerRepository,IMapper mapper) {
            _trainerRepository = trainerRepository;
            _mapper = mapper;

        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOld) return false;

            var emailExist = await _trainerRepository.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExist = await _trainerRepository.AnyAsync(m => m.Phone == model.Phone, ct);
            if (emailExist || phoneExist) return false;

            var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(model);
            trainer.CreatedAt = DateTime.Now;

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

      
      
        public async Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int Id, bool tracking = false, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == Id, false, ct);

            if (trainer is null)
                return null;
            return _mapper.Map<Trainer, TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct)
        {
            //Get data=>repo
            var trainer = await _trainerRepository.FirstOrDefaultAsync(m => m.Id == id, ct: ct);
            if (trainer is not null)
            {
            //mapinng
                return _mapper.Map<Trainer, UpdateTrainerViewModel>(trainer);

            }
            else
            {
                return null;
            }

        }

       
        public async Task<bool> RemovetrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(x => x.Id == id, true, ct);
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var emailExist = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            var phoneExist = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);
            if (emailExist || phoneExist) return false;

            var updateTrainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, true,ct: ct);
            if(updateTrainer is null) {return false;}
            
            _mapper.Map(model, updateTrainer);
            
            return await _trainerRepository.UpdateAsync(ct) > 0;


        }
    }
    }


