using CuboAPI_FactuSoft.Models;
using Microsoft.AnalysisServices.AdomdClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace CuboAPI_FactuSoft.Servicio
{
    public class CuboService
    {
        //Leer la conexión 
        private readonly string _connectionString = ConfigurationManager.AppSettings["CuboConexion"];

        //====  Reporte 1: Ventas por Categoría ====
        public List<ReporteVentaCategoria> GetVentasPorCategoria()
        {
            var resultados = new List<ReporteVentaCategoria>();

            //Consulta DAX del reporte
            string daxQuery = @"
                EVALUATE
                SUMMARIZECOLUMNS(
                    'DIM_PRODUCTO_DEST'[Categoria],
                    FILTER(
                        'DIM_TIEMPO_DEST',
                        'DIM_TIEMPO_DEST'[Anio] = 2025
                    ),
                    ""Ventas de Categoria"", [Total Ventas]
                )
                ORDER BY [Ventas de Categoria] DESC";
            // 3. Conexión y ejecución
            using (var conn = new AdomdConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new AdomdCommand(daxQuery, conn))
                using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    //Leer los resultados
                    while (reader.Read())
                    {
                        resultados.Add(new ReporteVentaCategoria
                        {
                            // Las columnas DAX no tienen nombre de tabla
                            Categoria = reader.GetString(0),
                            Ventas = reader.GetDecimal(1)
                        });
                    }
                }
            }
            return resultados;
        }
        // === REPORTE 2: TOP 5 CLIENTES ===
        public List<ReporteTopCliente> GetTop5Clientes()
        {
            var resultados = new List<ReporteTopCliente>();
            string daxQuery = @"
                EVALUATE
                TOPN(
                    5,
                    SUMMARIZECOLUMNS(
                        'DIM_CLIENTE_DEST'[Nombre],
                        ""Gasto Total por Cliente"", [Total Ventas]
                    ),
                    [Gasto Total por Cliente], DESC
               )
               ORDER BY [Gasto Total por Cliente] DESC";

            using (var conn = new AdomdConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new AdomdCommand(daxQuery, conn))
                using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    while (reader.Read())
                    {
                        resultados.Add(new ReporteTopCliente
                        {
                            NombreCliente = reader.GetString(0),
                            GastoTotal = reader.GetDecimal(1)
                        });
                    }
                }
            }
            return resultados;
        }
        // === REPORTE 3: VENTAS MENSUALES 2025 ===
        public List<ReporteVentaMes> GetVentasMensuales2025()
        {
            var resultados = new List<ReporteVentaMes>();
            string daxQuery = @"
                EVALUATE
                SUMMARIZECOLUMNS(
                    'DIM_TIEMPO_DEST'[Anio],
                    'DIM_TIEMPO_DEST'[NombreMes],
                    'DIM_TIEMPO_DEST'[Mes],
                    FILTER(
                        'DIM_TIEMPO_DEST',
                        'DIM_TIEMPO_DEST'[Anio] = 2025
                    ),
                    ""Ventas Mensuales"", [Total Ventas]
                )
                ORDER BY
                    'DIM_TIEMPO_DEST'[Anio] ASC,
                    'DIM_TIEMPO_DEST'[Mes] ASC"; // Orden cronológico

            using (var conn = new AdomdConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new AdomdCommand(daxQuery, conn))
                using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    while (reader.Read())
                    {
                        resultados.Add(new ReporteVentaMes
                        {
                            Anio = reader.GetInt32(0),
                            NombreMes = reader.GetString(1),
                            // La columna [Mes] (índice 2) se usa solo para ordenar
                            VentasMensuales = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return resultados;
        }

    }
}