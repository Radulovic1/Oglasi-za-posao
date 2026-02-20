using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Abstract;
using DAL.Abstract;
using Entities;
using Entities.Configuration;
using Entities.DTOs;

namespace BusinessLayer.Impl
{
    public class AuthService : IAuthService
    {
        private readonly IJwtService _jwtService;
        private readonly IKorisnikRepository _korisnikRepository;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            IJwtService jwtService,
            IKorisnikRepository korisnikRepository,
            JwtSettings jwtSettings)
        {
            _jwtService = jwtService;
            _korisnikRepository = korisnikRepository;
            _jwtSettings = jwtSettings;
        }

        public AuthResponse? Register(RegisterRequest request)
        {
            var existingUser =
                _korisnikRepository.GetByNazivKorisnika(request.NazivKorisnika);

            if (request.NazivKorisnika == existingUser.NazivKorisnika)
                return null;

            var existingEmail =
                _korisnikRepository.GetByEmail(request.Email);

            if (existingEmail.EmailKorisnika == request.Email)
                return null;

            var korisnik = new Korisnik
            {
                NazivKorisnika = request.NazivKorisnika,
                EmailKorisnika = request.Email,
                LozinkaHashKorisnika =
                    BCrypt.Net.BCrypt.HashPassword(request.Password),

                TipKorisnika = request.TipKorisnika,
                DatumRegistracije = DateTime.UtcNow
            };

            korisnik.RefreshToken =
                _jwtService.GenerateRefreshToken();

            korisnik.RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(
                    _jwtSettings.RefreshTokenExpirationDays);

            var success = _korisnikRepository.Add(korisnik);

            if (!success)
                return null;

            var createdUser =
                _korisnikRepository.GetByNazivKorisnika(
                    korisnik.NazivKorisnika!);

            if (createdUser == null)
                return null;

            var accessToken =
                _jwtService.GenerateAccessToken(
                    createdUser.IdKorisnika,
                    createdUser.NazivKorisnika!,
                    createdUser.EmailKorisnika!,
                    createdUser.TipKorisnika!
                );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = createdUser.RefreshToken!,
                ExpiresIn =
                    _jwtSettings.AccessTokenExpirationMinutes * 60,

                Username = createdUser.NazivKorisnika!,
                Email = createdUser.EmailKorisnika!,
                UserId = createdUser.IdKorisnika,
                Role = createdUser.TipKorisnika!
            };
        }

        public AuthResponse? Login(LoginRequest request)
        {
            var korisnik =
                _korisnikRepository.GetByNazivKorisnika(
                    request.Username);

            if (korisnik == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    korisnik.LozinkaHashKorisnika))
                return null;

            korisnik.RefreshToken =
                _jwtService.GenerateRefreshToken();

            korisnik.RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(
                    _jwtSettings.RefreshTokenExpirationDays);

            _korisnikRepository.Update(korisnik);

            var accessToken =
                _jwtService.GenerateAccessToken(
                    korisnik.IdKorisnika,
                    korisnik.NazivKorisnika!,
                    korisnik.EmailKorisnika!,
                    korisnik.TipKorisnika!
                );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = korisnik.RefreshToken!,
                ExpiresIn =
                    _jwtSettings.AccessTokenExpirationMinutes * 60,

                Username = korisnik.NazivKorisnika!,
                Email = korisnik.EmailKorisnika!,
                UserId = korisnik.IdKorisnika,
                Role = korisnik.TipKorisnika!
            };
        }

        public AuthResponse? RefreshToken(string refreshToken)
        {
            var korisnik =
                _korisnikRepository.GetByRefreshToken(refreshToken);

            if (korisnik == null ||
                korisnik.RefreshTokenExpiry < DateTime.UtcNow)
                return null;

            korisnik.RefreshToken =
                _jwtService.GenerateRefreshToken();

            korisnik.RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(
                    _jwtSettings.RefreshTokenExpirationDays);

            _korisnikRepository.Update(korisnik);

            var accessToken =
                _jwtService.GenerateAccessToken(
                    korisnik.IdKorisnika,
                    korisnik.NazivKorisnika!,
                    korisnik.EmailKorisnika!,
                    korisnik.TipKorisnika!
                );

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = korisnik.RefreshToken!,
                ExpiresIn =
                    _jwtSettings.AccessTokenExpirationMinutes * 60,

                Username = korisnik.NazivKorisnika!,
                Email = korisnik.EmailKorisnika!,
                UserId = korisnik.IdKorisnika,
                Role = korisnik.TipKorisnika!
            };
        }

        public Korisnik? GetUserById(int userId)
        {
            return _korisnikRepository.Get(userId);
        }

        public bool ChangePassword(
            int userId,
            string oldPassword,
            string newPassword)
        {
            var korisnik =
                _korisnikRepository.Get(userId);

            if (korisnik == null)
                return false;

            if (!BCrypt.Net.BCrypt.Verify(
                    oldPassword,
                    korisnik.LozinkaHashKorisnika))
                return false;

            korisnik.LozinkaHashKorisnika =
                BCrypt.Net.BCrypt.HashPassword(newPassword);

            _korisnikRepository.Update(korisnik);

            return true;
        }
    }
}

