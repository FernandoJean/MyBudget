using MyBudget.Application.UseCases.Users.Exceptions;
using MyBudget.Application.UseCases.Users.Interfaces;
using MyBudget.Domain.Dtos.User;
using MyBudget.Domain.Entities;
using MyBudget.Domain.Exceptions.Repositories;
using MyBudget.Domain.Interfaces.Repositories;
using MyBudget.Domain.Interfaces.Services;

namespace MyBudget.Application.UseCases.Users
{
    public sealed class CreateUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher) : ICreateUserUseCase
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;

        public async Task<UserResponseDto> CreateUser(CreateUserRequestDto createUserDto, CancellationToken ctx)
        {
            var normalizedEmail = createUserDto.Email.Trim().ToLowerInvariant();

            var passwordHash = _passwordHasher.Hash(createUserDto.Password);

            var user = new User(createUserDto.Name.Trim(), normalizedEmail, passwordHash);

            try
            {
                await _userRepository.AddAsync(user, ctx);
            }
            catch (DuplicateEntryException)
            {
                throw new UserAlreadyExistsException(normalizedEmail);
            }

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }
    }
}