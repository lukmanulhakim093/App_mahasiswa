-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Server version:               8.0.45 - MySQL Community Server - GPL
-- Server OS:                    Win64
-- HeidiSQL Version:             12.22.0.7382
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Dumping database structure for db_mahasiswa
DROP DATABASE IF EXISTS `db_mahasiswa`;
CREATE DATABASE IF NOT EXISTS `db_mahasiswa` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `db_mahasiswa`;

-- Dumping structure for table db_mahasiswa.admin
DROP TABLE IF EXISTS `admin`;
CREATE TABLE IF NOT EXISTS `admin` (
  `admin_id` int NOT NULL AUTO_INCREMENT,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `nama_admin` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (`admin_id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Dumping data for table db_mahasiswa.admin: ~1 rows (approximately)
DELETE FROM `admin`;
INSERT INTO `admin` (`admin_id`, `username`, `password_hash`, `nama_admin`) VALUES
	(1, 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrator');

-- Dumping structure for table db_mahasiswa.mahasiswa
DROP TABLE IF EXISTS `mahasiswa`;
CREATE TABLE IF NOT EXISTS `mahasiswa` (
  `mahasiswa_id` int NOT NULL AUTO_INCREMENT,
  `nim` varchar(20) NOT NULL,
  `nama_mahasiswa` varchar(100) NOT NULL,
  `jenis_kelamin` varchar(15) DEFAULT NULL,
  `tempat_lahir` varchar(50) DEFAULT NULL,
  `tanggal_lahir` date DEFAULT NULL,
  `alamat` varchar(200) DEFAULT NULL,
  `no_hp` varchar(15) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`mahasiswa_id`),
  UNIQUE KEY `nim` (`nim`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Dumping data for table db_mahasiswa.mahasiswa: ~2 rows (approximately)
DELETE FROM `mahasiswa`;
INSERT INTO `mahasiswa` (`mahasiswa_id`, `nim`, `nama_mahasiswa`, `jenis_kelamin`, `tempat_lahir`, `tanggal_lahir`, `alamat`, `no_hp`, `email`) VALUES
	(1, '08351402', 'zee', 'Laki-laki', 'Bawan', '2026-11-28', 'Bawan', '0808080808', 'zee@email.com'),
	(2, '08351401', 'Lukman', 'Laki-laki', 'Bawan', '2000-11-29', 'Jogja', '080808080808', 'lukman@email.com');

-- Dumping structure for table db_mahasiswa.pendaftaran
DROP TABLE IF EXISTS `pendaftaran`;
CREATE TABLE IF NOT EXISTS `pendaftaran` (
  `pendaftaran_id` int NOT NULL AUTO_INCREMENT,
  `mahasiswa_id` int NOT NULL,
  `prodi_id` int NOT NULL,
  `tanggal_daftar` date NOT NULL,
  `tahun_akademik` varchar(9) NOT NULL,
  `status_pendaftaran` varchar(20) NOT NULL DEFAULT 'Menunggu',
  PRIMARY KEY (`pendaftaran_id`),
  KEY `FK_Pendaftaran_Mahasiswa` (`mahasiswa_id`),
  KEY `FK_Pendaftaran_Prodi` (`prodi_id`),
  CONSTRAINT `FK_Pendaftaran_Mahasiswa` FOREIGN KEY (`mahasiswa_id`) REFERENCES `mahasiswa` (`mahasiswa_id`),
  CONSTRAINT `FK_Pendaftaran_Prodi` FOREIGN KEY (`prodi_id`) REFERENCES `program_studi` (`prodi_id`),
  CONSTRAINT `CK_Status_Pendaftaran` CHECK ((`status_pendaftaran` in (_utf8mb4'Menunggu',_utf8mb4'Diterima',_utf8mb4'Aktif',_utf8mb4'Ditolak')))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Dumping data for table db_mahasiswa.pendaftaran: ~0 rows (approximately)
DELETE FROM `pendaftaran`;
INSERT INTO `pendaftaran` (`pendaftaran_id`, `mahasiswa_id`, `prodi_id`, `tanggal_daftar`, `tahun_akademik`, `status_pendaftaran`) VALUES
	(1, 2, 1, '2026-11-29', '2026-2027', 'Menunggu');

-- Dumping structure for table db_mahasiswa.program_studi
DROP TABLE IF EXISTS `program_studi`;
CREATE TABLE IF NOT EXISTS `program_studi` (
  `prodi_id` int NOT NULL AUTO_INCREMENT,
  `kode_prodi` varchar(10) NOT NULL,
  `nama_prodi` varchar(100) NOT NULL,
  `jenjang` varchar(10) NOT NULL,
  `akreditasi` varchar(10) DEFAULT NULL,
  PRIMARY KEY (`prodi_id`),
  UNIQUE KEY `kode_prodi` (`kode_prodi`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Dumping data for table db_mahasiswa.program_studi: ~4 rows (approximately)
DELETE FROM `program_studi`;
INSERT INTO `program_studi` (`prodi_id`, `kode_prodi`, `nama_prodi`, `jenjang`, `akreditasi`) VALUES
	(1, 'TI01', 'Teknik Informatika', 'S1', 'Baik'),
	(2, 'SI01', 'Sistem Informasi', 'S1', 'Baik'),
	(3, 'MI01', 'Manajemen Informatika', 'D3', 'Baik'),
	(4, 'AK01', 'Akuntansi', 'S1', 'Baik');

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
