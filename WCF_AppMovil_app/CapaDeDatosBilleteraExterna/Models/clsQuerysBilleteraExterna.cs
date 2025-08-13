using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosBilleteraExterna.Models
{
    public static class clsQuerysBillElectExterna
    {
        public static string SQL_INSERT_GENERATION_QR = @"INSERT INTO coopcrea.capta_billelect_externa (
                                                            codigo_institucion,
                                                            codigo_sucursal,
                                                            monto,
                                                            codigo_transaccion,                                                           
                                                            terminal,
                                                            identificacion_socio,
                                                            identificacion_cajera,
                                                            nombre_cajera,
                                                            ciudad,
                                                            direccion_sucursal,
                                                            nombre_sucursal,
                                                            estado,
                                                            numero_sucursal_entidad
                                                        ) VALUES (
                                                            :codigo_institucion,
                                                            :codigo_sucursal,
                                                            :monto,
                                                            :codigo_transaccion,
                                                            :terminal,
                                                            :identificacion_socio,
                                                            :identificacion_cajera,
                                                            :nombre_cajera,
                                                            :ciudad,
                                                            :direccion_sucursal,
                                                            :nombre_sucursal,
                                                            :estado,
                                                            :numero_sucursal_entidad
                                                        )";

        public static string SQL_INSERT_PAYMENT_QR = @"INSERT INTO coopcrea.capta_billelect_externa (
                                                        codigo_institucion,
                                                        codigo_sucursal,
                                                        monto,
                                                        codigo_transaccion,
                                                        terminal,
                                                        identificacion_socio,
                                                        identificacion_cajera,
                                                        nombre_cajera,
                                                        ciudad,
                                                        direccion_sucursal,
                                                        nombre_sucursal,
                                                        estado,
                                                        codigo_movimiento,
                                                        uuid_transaccion,
                                                        numero_sucursal_entidad                                                      
                                                    ) VALUES (
                                                        :codigo_institucion,
                                                        :codigo_sucursal,
                                                        :monto,
                                                        :codigo_transaccion,
                                                        :terminal,
                                                        :identificacion_socio,
                                                        :identificacion_cajera,
                                                        :nombre_cajera,
                                                        :ciudad,
                                                        :direccion_sucursal,
                                                        :nombre_sucursal,
                                                        :estado,
                                                        :codigo_movimiento,
                                                        :uuid_transaccion,
                                                        :numero_sucursal_entidad
                                                    )";

        public static string SQL_INSERT_REVERSE_PAYMENT_QR = @"INSERT INTO coopcrea.capta_billelect_externa (
                                                        codigo_institucion,
                                                        codigo_sucursal,
                                                        monto,
                                                        codigo_transaccion,                                                       
                                                        terminal,
                                                        identificacion_socio,
                                                        identificacion_cajera,
                                                        nombre_cajera,
                                                        ciudad,
                                                        direccion_sucursal,
                                                        nombre_sucursal,
                                                        estado,
                                                        codigo_movimiento,
                                                        codigo_reverso,
                                                        uuid_transaccion,
                                                        numero_factura,
                                                        observacion_reverso,
                                                        numero_sucursal_entidad
                                                    ) VALUES (
                                                        :codigo_institucion,
                                                        :codigo_sucursal,
                                                        :monto,
                                                        :codigo_transaccion,
                                                        :terminal,
                                                        :identificacion_socio,
                                                        :identificacion_cajera,
                                                        :nombre_cajera,
                                                        :ciudad,
                                                        :direccion_sucursal,
                                                        :nombre_sucursal,
                                                        :estado,
                                                        :codigo_movimiento,
                                                        :codigo_reverso,
                                                        :uuid_transaccion,
                                                        :numero_factura,
                                                        :observacion_reverso,
                                                        :numero_sucursal_entidad
                                                    )";

        public static string SQL_UPDATE_TRANSACTION_QR = @"UPDATE coopcrea.capta_billelect_externa
                                                        SET
                                                            fhasta = systimestamp
                                                        WHERE
                                                                codigo_transaccion = :codigo_transaccion
                                                            AND estado = :estado
                                                            AND fhasta = TO_DATE('31/12/2999', 'DD/MM/YYYY')";

        public static string SQL_VALIDATE_PAYMENT_QR = @"SELECT
                                                            *
                                                        FROM
                                                            coopcrea.capta_billelect_externa
                                                        WHERE
                                                                codigo_transaccion = :codigo_transaccion
                                                            AND fhasta = TO_DATE('31/12/2999', 'DD/MM/YYYY')";

        public static string SQL_INFO_PAYMENT_QR = @"SELECT
                                                        *
                                                    FROM
                                                        coopcrea.capta_billelect_externa
                                                    WHERE
                                                            uuid_transaccion = :uuid_transaccion
                                                        AND fhasta = TO_DATE('31/12/2999', 'dd/mm/yyyy')
                                                        AND estado = 'PAGADO'";

        public static string SQL_VALIDATE_REVERSE_QR = @"SELECT
                                                        *
                                                    FROM
                                                        coopcrea.capta_billelect_externa
                                                    WHERE
                                                            uuid_transaccion = :uuid_transaccion
                                                        AND fhasta = TO_DATE('31/12/2999', 'dd/mm/yyyy')
                                                        AND estado = 'REVERSADO'";

        public static string SQL_INFO_TRANSACTION = @"SELECT
                                                            *
                                                        FROM
                                                            coopcrea.capta_transf_entre_cuen
                                                        WHERE
                                                                numero_transfer = :numero_transfer
                                                            AND trunc(fecha) = trunc(sysdate)";

        public static string SQL_IDS_TRANSACTION = @"SELECT
                                                        'O'              tipo,
                                                        cuen_cedula_bene cedula_trx,
                                                        codigo_socio
                                                    FROM
                                                        coopcrea.capta_cuentas_socios
                                                    WHERE
                                                        cuen_numero_cuenta = :cuenta_origen
                                                    UNION
                                                    SELECT
                                                        'D'              tipo,
                                                        cuen_cedula_bene cedula_trx,
                                                        codigo_socio
                                                    FROM
                                                        coopcrea.capta_cuentas_socios
                                                    WHERE
                                                        cuen_numero_cuenta = :cuenta_destino";

        public static string SQL_VERIFICA_SUCURSAL = @"SELECT
                                                            *
                                                        FROM
                                                            coopcrea.capta_billelect_sucursal
                                                        WHERE
                                                                cbs_codigo = :codigo_sucursal
                                                            AND codigo_institucion = :codigo_institucion";

        public static string SQL_VALIDATE_QR_TRANSACTION = @"SELECT
                                                                *
                                                            FROM
                                                                coopcrea.capta_billelect_externa
                                                            WHERE
                                                                    codigo_transaccion = :codigo_transaccion
                                                                AND fhasta = TO_DATE('31/12/2999', 'dd/mm/yyyy')";
    }
}
