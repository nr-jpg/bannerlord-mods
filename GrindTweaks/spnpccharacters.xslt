<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="xml" indent="yes" encoding="utf-8"/>

    <!-- Identity transformation -->
    <xsl:template match="@* | node()">
        <xsl:copy>
            <xsl:apply-templates select="@* | node()"/>
        </xsl:copy>
    </xsl:template>

    <!-- Remove horse upgrade requirements -->
    <xsl:template match="@upgrade_requires">
        <xsl:if test="not(contains(., 'horse'))">
            <xsl:copy/>
        </xsl:if>
    </xsl:template>

</xsl:stylesheet>