import { BdoReferenceKind } from "../enums/BdoReferenceKind";
import { MetaDataDto } from "../../meta/MetaDataDto";
import { ExpressionDto } from "../expression/ExpressionDto";

export interface ReferenceDto {
    id: string;
    kind: BdoReferenceKind;
    expression: ExpressionDto;
    meta: MetaDataDto;
}
